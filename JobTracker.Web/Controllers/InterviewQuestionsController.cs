using JobTracker.Application.DTOs.InterviewQuestion;
using JobTracker.Application.Interfaces;
using JobTracker.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobTracker.Web.Controllers
{
    [Authorize]
    public class InterviewQuestionsController : Controller
    {
        private readonly IInterviewQuestionService _service;
        private readonly ILogger<InterviewQuestionsController> _logger;
        private static readonly string[] Difficulties = { "Easy", "Medium", "Hard" };

        public InterviewQuestionsController(
            IInterviewQuestionService service,
            ILogger<InterviewQuestionsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string category = "", int page = 1, CancellationToken ct = default)
        {
            const int pageSize = 10;

            var result = await _service.GetPagedAsync(page, pageSize, category, ct);
            var categories = await _service.GetCategoriesAsync(ct);

            // Count totals before paging for the stats row
            var allForCount = await _service.GetAllAsync(category, ct);

            var viewModel = new InterviewQuestionsPageViewModel
            {
                Categories = categories.ToList(),
                SelectedCategory = category,
                BuiltInCount = allForCount.Count(q => q.IsBuiltIn),
                CustomCount = allForCount.Count(q => !q.IsBuiltIn),
                Pagination = PaginationViewModel.Create(result.TotalCount, page, pageSize),
                Questions = result.Items.Select(q => new InterviewQuestionViewModel
                {
                    Id = q.Id,
                    Category = q.Category,
                    Question = q.Question,
                    Answer = q.Answer,
                    Difficulty = q.Difficulty,
                    IsBuiltIn = q.IsBuiltIn
                }).ToList()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Create(CancellationToken ct)
        {
            var categories = await _service.GetCategoriesAsync(ct);
            return View(new CreateInterviewQuestionViewModel
            {
                Categories = categories.ToList(),
                Difficulties = new SelectList(Difficulties)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateInterviewQuestionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = (await _service.GetCategoriesAsync(ct)).ToList();
                model.Difficulties = new SelectList(Difficulties, model.Difficulty);
                return View(model);
            }

            try
            {
                await _service.CreateAsync(new CreateInterviewQuestionDto
                {
                    Category = model.Category,
                    Question = model.Question,
                    Answer = model.Answer,
                    Difficulty = model.Difficulty
                }, ct);

                TempData["Success"] = "Question added successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create interview question.");
                ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
                model.Categories = (await _service.GetCategoriesAsync(ct)).ToList();
                model.Difficulties = new SelectList(Difficulties, model.Difficulty);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var question = await _service.GetByIdAsync(id, ct);
            var categories = await _service.GetCategoriesAsync(ct);

            return View(new EditInterviewQuestionViewModel
            {
                Id = question.Id,
                IsBuiltIn = question.IsBuiltIn,
                Category = question.Category,
                Question = question.Question,
                Answer = question.Answer,
                Difficulty = question.Difficulty,
                Categories = categories.ToList(),
                Difficulties = new SelectList(Difficulties, question.Difficulty)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            EditInterviewQuestionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = (await _service.GetCategoriesAsync(ct)).ToList();
                model.Difficulties = new SelectList(Difficulties, model.Difficulty);
                return View(model);
            }

            try
            {
                await _service.UpdateAsync(new UpdateInterviewQuestionDto
                {
                    Id = model.Id,
                    Category = model.Category,
                    Question = model.Question,
                    Answer = model.Answer,
                    Difficulty = model.Difficulty
                }, ct);

                TempData["Success"] = "Question updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update interview question {Id}.", model.Id);
                ModelState.AddModelError(string.Empty, "Failed to save. Please try again.");
                model.Categories = (await _service.GetCategoriesAsync(ct)).ToList();
                model.Difficulties = new SelectList(Difficulties, model.Difficulty);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            try
            {
                await _service.DeleteAsync(id, ct);
                TempData["Success"] = "Question deleted.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete question {Id}.", id);
                TempData["Error"] = "Failed to delete.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
