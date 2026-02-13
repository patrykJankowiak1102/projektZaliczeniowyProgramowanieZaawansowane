using Microsoft.EntityFrameworkCore;
using Projekt.Models.Entities;
using Projekt.Models.ViewModels;
using Projekt.Repositories.Interfaces;
using Projekt.Services.Interfaces;

namespace Projekt.Services.Implementations;

public class CaseService : ICaseService
{
    private readonly ICaseRepository _caseRepository;
    private readonly IDocumentRepository _documentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CaseService(ICaseRepository caseRepository, IDocumentRepository documentRepository, IUnitOfWork unitOfWork)
    {
        _caseRepository = caseRepository;
        _documentRepository = documentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CaseListViewModel> GetListViewModelAsync(string? phrase, string sortBy, string sortDir, int pageNumber, int pageSize)
    {
        var query = _caseRepository.Query().Include(@case => @case.Documents).AsQueryable();

        if (!string.IsNullOrWhiteSpace(phrase))
        {
            var normalized = phrase.Trim().ToLower();
            query = query.Where(@case => @case.Title.ToLower().Contains(normalized));
        }

        var descending = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);

        query = sortBy.ToLower() switch
        {
            "title" => descending ? query.OrderByDescending(@case => @case.Title) : query.OrderBy(@case => @case.Title),
            "status" => descending ? query.OrderByDescending(@case => @case.Status) : query.OrderBy(@case => @case.Status),
            "documents" => descending ? query.OrderByDescending(@case => @case.Documents.Count) : query.OrderBy(@case => @case.Documents.Count),
            _ => descending ? query.OrderByDescending(@case => @case.CreatedAt) : query.OrderBy(@case => @case.CreatedAt)
        };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(@case => new CaseListItemViewModel
            {
                Id = @case.Id,
                Title = @case.Title,
                Status = @case.Status,
                CreatedAt = @case.CreatedAt,
                ClosedAt = @case.ClosedAt,
                DocumentsCount = @case.Documents.Count
            })
            .ToListAsync();

        return new CaseListViewModel
        {
            Phrase = phrase,
            SortBy = sortBy,
            SortDir = sortDir,
            PagedCases = new PagedResult<CaseListItemViewModel>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            }
        };
    }

    public async Task<CaseCreateViewModel> GetCreateViewModelAsync()
    {
        var openDocuments = await _documentRepository.Query()
            .OrderByDescending(document => document.ReceivedDate)
            .Select(document => new DocumentListItemViewModel
            {
                Id = document.Id,
                Number = document.Number,
                Name = document.Name,
                SenderName = string.Empty,
                CaseTitle = string.Empty,
                ReceivedDate = document.ReceivedDate,
                IsResolved = document.IsResolved
            })
            .ToListAsync();

        return new CaseCreateViewModel
        {
            OpenDocuments = openDocuments
        };
    }

    public async Task<(bool Success, List<string> Errors)> CreateAsync(CaseCreateViewModel model)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(model.Title))
        {
            errors.Add("Tytuł sprawy jest wymagany.");
        }

        if (errors.Count > 0)
        {
            return (false, errors);
        }

        await using var transaction = await _unitOfWork.BeginTransactionAsync();

        try
        {
            var @case = new Case
            {
                Title = model.Title.Trim(),
                Status = CaseStatus.InProgress,
                CreatedAt = DateTime.UtcNow
            };

            await _caseRepository.AddAsync(@case);
            await _unitOfWork.SaveChangesAsync();

            if (model.DocumentIds.Count > 0)
            {
                var documents = await _documentRepository.GetListAsync(document => model.DocumentIds.Contains(document.Id));
                foreach (var document in documents)
                {
                    document.CaseId = @case.Id;
                    document.UpdatedAt = DateTime.UtcNow;
                }
            }

            await _unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, []);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<CaseEditViewModel?> GetEditViewModelAsync(int id)
    {
        var @case = await _caseRepository.GetByIdAsync(id);
        if (@case is null)
        {
            return null;
        }

        return new CaseEditViewModel
        {
            Id = @case.Id,
            Title = @case.Title,
            Status = @case.Status
        };
    }

    public async Task<(bool Success, List<string> Errors)> UpdateAsync(CaseEditViewModel model)
    {
        var @case = await _caseRepository.GetByIdAsync(model.Id);
        if (@case is null)
        {
            return (false, ["Nie znaleziono sprawy."]);
        }

        if (string.IsNullOrWhiteSpace(model.Title))
        {
            return (false, ["Tytuł sprawy jest wymagany."]);
        }

        @case.Title = model.Title.Trim();
        @case.Status = model.Status;
        @case.ClosedAt = model.Status == CaseStatus.Closed ? DateTime.UtcNow : null;

        _caseRepository.Update(@case);
        await _unitOfWork.SaveChangesAsync();

        return (true, []);
    }
}
