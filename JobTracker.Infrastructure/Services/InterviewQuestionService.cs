using AutoMapper;
using JobTracker.Application.DTOs.InterviewQuestion;
using JobTracker.Application.Exceptions;
using JobTracker.Application.Interfaces;
using JobTracker.Domain.Entities;
using JobTracker.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Infrastructure.Services
{
    public class InterviewQuestionService : IInterviewQuestionService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly ILogger<InterviewQuestionService> _logger;

        public InterviewQuestionService(
            IUnitOfWork uow, IMapper mapper,
            ILogger<InterviewQuestionService> logger)
        {
            _uow = uow;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IReadOnlyList<InterviewQuestionDto>> GetAllAsync(
            string category = "", CancellationToken ct = default)
        {
            var questions = string.IsNullOrEmpty(category)
                ? await _uow.InterviewQuestions.GetAllAsync(ct)
                : await _uow.InterviewQuestions.FindAsync(
                    q => q.Category == category, ct);

            // Built-in questions appear after user questions
            var ordered = questions
                .OrderBy(q => q.IsBuiltIn)
                .ThenBy(q => q.Category)
                .ToList();

            return _mapper.Map<IReadOnlyList<InterviewQuestionDto>>(ordered);
        }

        public async Task<(IReadOnlyList<InterviewQuestionDto> Items, int TotalCount)> GetPagedAsync(
                int page, int pageSize, string category = "", CancellationToken ct = default)
        {
            var all = await GetAllAsync(category, ct);
            var total = all.Count;
            var items = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (items, total);
        }

        public async Task<IReadOnlyList<string>> GetCategoriesAsync(
            CancellationToken ct = default)
        {
            var all = await _uow.InterviewQuestions.GetAllAsync(ct);
            return all.Select(q => q.Category).Distinct().OrderBy(c => c).ToList();
        }

        public async Task<InterviewQuestionDto> GetByIdAsync(
            int id, CancellationToken ct = default)
        {
            var entity = await _uow.InterviewQuestions.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(InterviewQuestion), id);

            return _mapper.Map<InterviewQuestionDto>(entity);
        }

        public async Task<InterviewQuestionDto> CreateAsync(
            CreateInterviewQuestionDto dto, CancellationToken ct = default)
        {
            var entity = _mapper.Map<InterviewQuestion>(dto);
            entity.IsBuiltIn = false;

            await _uow.InterviewQuestions.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Interview question created: {Q}", entity.Question);
            return _mapper.Map<InterviewQuestionDto>(entity);
        }

        public async Task UpdateAsync(
            UpdateInterviewQuestionDto dto, CancellationToken ct = default)
        {
            var entity = await _uow.InterviewQuestions.GetByIdAsync(dto.Id, ct)
                ?? throw new NotFoundException(nameof(InterviewQuestion), dto.Id);

            _mapper.Map(dto, entity);
            await _uow.InterviewQuestions.UpdateAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Interview question updated: {Id}", dto.Id);
        }

        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var entity = await _uow.InterviewQuestions.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(InterviewQuestion), id);

            await _uow.InterviewQuestions.DeleteAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Interview question deleted: {Id}", id);
        }
    }
}
