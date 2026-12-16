namespace JobTracker.Web.Services;

public sealed class CvInfo
{
    public string DisplayName { get; init; } = string.Empty;
    public string Extension { get; init; } = string.Empty;
    public long SizeBytes { get; init; }
    public DateTime UploadedUtc { get; init; }
    public string PhysicalPath { get; init; } = string.Empty;
    public string ContentType { get; init; } = "application/octet-stream";
    public bool CanPreview => Extension == ".pdf";

    public string SizeText => SizeBytes switch
    {
        < 1024 => $"{SizeBytes} B",
        < 1024 * 1024 => $"{SizeBytes / 1024.0:0.#} KB",
        _ => $"{SizeBytes / (1024.0 * 1024.0):0.#} MB"
    };
}

/// <summary>
/// Keeps one CV on disk under App_Data/cv. No database change needed.
/// Files are never served from wwwroot, only through ProfileController after sign-in.
/// </summary>
public sealed class CvStorage
{
    public const long MaxBytes = 5 * 1024 * 1024;
    private static readonly Dictionary<string, string> ContentTypes = new()
    {
        [".pdf"] = "application/pdf",
        [".doc"] = "application/msword",
        [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
    };

    private readonly string _root;

    public CvStorage(IWebHostEnvironment env)
    {
        _root = Path.Combine(env.ContentRootPath, "App_Data", "cv");
    }

    // JobTracker is a single-user app with one profile, so there is one CV file.
    private const string Key = "profile";

    public CvInfo? Find()
    {
        var key = Key;
        if (!Directory.Exists(_root)) return null;

        foreach (var ext in ContentTypes.Keys)
        {
            var path = Path.Combine(_root, key + ext);
            if (!File.Exists(path)) continue;

            var info = new FileInfo(path);
            var namePath = Path.Combine(_root, key + ".name");
            var display = File.Exists(namePath) ? File.ReadAllText(namePath).Trim() : "My CV" + ext;
            return new CvInfo
            {
                DisplayName = string.IsNullOrWhiteSpace(display) ? "My CV" + ext : display,
                Extension = ext,
                SizeBytes = info.Length,
                UploadedUtc = info.LastWriteTimeUtc,
                PhysicalPath = path,
                ContentType = ContentTypes[ext]
            };
        }
        return null;
    }

    public async Task<(bool Ok, string? Error)> SaveAsync(IFormFile? file)
    {
        var key = Key;
        if (file == null || file.Length == 0) return (false, "Choose a file to upload.");
        if (file.Length > MaxBytes) return (false, "The file is larger than 5 MB. Upload a smaller file.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!ContentTypes.ContainsKey(ext)) return (false, "Only PDF, DOC or DOCX files are allowed.");

        // Check the real file signature, not just the extension
        var header = new byte[8];
        await using (var probe = file.OpenReadStream())
        {
            var read = await probe.ReadAsync(header.AsMemory(0, header.Length));
            if (read < 4 || !SignatureMatches(ext, header))
                return (false, "This file doesn't look like a valid " + ext.TrimStart('.').ToUpperInvariant() + ".");
        }

        Directory.CreateDirectory(_root);
        Remove(key);

        var target = Path.Combine(_root, key + ext);
        await using (var output = File.Create(target))
        {
            await file.CopyToAsync(output);
        }

        var display = SafeDisplayName(file.FileName);
        await File.WriteAllTextAsync(Path.Combine(_root, key + ".name"), display);
        return (true, null);
    }

    public bool Delete()
    {
        return Remove(Key);
    }

    private bool Remove(string key)
    {
        var removed = false;
        if (!Directory.Exists(_root)) return false;
        foreach (var ext in ContentTypes.Keys)
        {
            var p = Path.Combine(_root, key + ext);
            if (File.Exists(p)) { File.Delete(p); removed = true; }
        }
        var n = Path.Combine(_root, key + ".name");
        if (File.Exists(n)) File.Delete(n);
        return removed;
    }

    private static bool SignatureMatches(string ext, byte[] h) => ext switch
    {
        ".pdf" => h[0] == 0x25 && h[1] == 0x50 && h[2] == 0x44 && h[3] == 0x46,                   // %PDF
        ".docx" => h[0] == 0x50 && h[1] == 0x4B && h[2] == 0x03 && h[3] == 0x04,                  // PK.. (zip)
        ".doc" => h[0] == 0xD0 && h[1] == 0xCF && h[2] == 0x11 && h[3] == 0xE0,                   // OLE2
        _ => false
    };

    private static string SafeDisplayName(string original)
    {
        var name = Path.GetFileName(original);
        var clean = new string(name.Where(c => !char.IsControl(c) && c != '<' && c != '>' && c != '"').ToArray());
        if (clean.Length > 100) clean = clean[..100];
        return string.IsNullOrWhiteSpace(clean) ? "My CV" : clean;
    }
}