using JobTracker.Application.DTOs.InterviewQuestion;
using JobTracker.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Interfaces
{
    public interface IInterviewQuestionService
    {
        Task<IReadOnlyList<InterviewQuestionDto>> GetAllAsync(
            string category = "", CancellationToken ct = default);

        Task<(IReadOnlyList<InterviewQuestionDto> Items, int TotalCount)> GetPagedAsync(
            int page, int pageSize, string category = "",
            CancellationToken ct = default);

        Task<IReadOnlyList<string>> GetCategoriesAsync(
            CancellationToken ct = default);

        Task<InterviewQuestionDto> GetByIdAsync(
            int id, CancellationToken ct = default);

        Task<InterviewQuestionDto> CreateAsync(
            CreateInterviewQuestionDto dto, CancellationToken ct = default);

        Task UpdateAsync(
            UpdateInterviewQuestionDto dto, CancellationToken ct = default);

        Task DeleteAsync(int id, CancellationToken ct = default);
    }
}
