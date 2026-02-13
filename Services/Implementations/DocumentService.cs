using Microsoft.EntityFrameworkCore;
using Projekt.Models.Entities;
using Projekt.Models.ViewModels;
using Projekt.Repositories.Interfaces;
using Projekt.Services.Interfaces;

namespace Projekt.Services.Implementations;

public class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _documentRepository;
    private readonly ICaseRepository _caseRepository;
    private readonly ISenderRepository _senderRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DocumentService(
        IDocumentRepository documentRepository,
        ICaseRepository caseRepository,
        ISenderRepository senderRepository,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork)
    {
        _documentRepository = documentRepository;
        _caseRepository = caseRepository;
        _senderRepository = senderRepository;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<DocumentListViewModel> GetListViewModelAsync(DocumentFilterViewModel filters, string sortBy, string sortDir, int pageNumber, int pageSize)
    {
        var query = ApplyDocumentFilters(
            _documentRepository.Query()
                .Include(document => document.Sender)
                .Include(document => document.Case)
                .Include(document => document.AssignedEmployee),
            filters);

        query = ApplySorting(query, sortBy, sortDir);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(document => new DocumentListItemViewModel
            {
                Id = document.Id,
                Number = document.Number,
                Name = document.Name,
                SenderName = document.Sender!.Name,
                CaseTitle = document.Case!.Title,
                AssignedEmployeeName = document.AssignedEmployee != null ? document.AssignedEmployee.FullName : null,
                ReceivedDate = document.ReceivedDate,
                IsResolved = document.IsResolved,
                ResolvedDate = document.ResolvedDate
            })
            .ToListAsync();

        return new DocumentListViewModel
        {
            Filters = filters,
            SortBy = sortBy,
            SortDir = sortDir,
            Cases = await _caseRepository.Query()
                .OrderBy(@case => @case.Title)
                .Select(@case => new SelectOptionViewModel { Id = @case.Id, Name = @case.Title })
                .ToListAsync(),
            Employees = await _employeeRepository.Query()
                .OrderBy(employee => employee.FullName)
                .Select(employee => new SelectOptionViewModel { Id = employee.Id, Name = employee.FullName })
                .ToListAsync(),
            PagedDocuments = new PagedResult<DocumentListItemViewModel>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            }
        };
    }

    public async Task<DocumentDetailsViewModel?> GetDetailsAsync(int id)
    {
        return await _documentRepository.Query()
            .Where(document => document.Id == id)
            .Include(document => document.Sender)
            .Include(document => document.Case)
            .Include(document => document.AssignedEmployee)
            .Select(document => new DocumentDetailsViewModel
            {
                Id = document.Id,
                Number = document.Number,
                Name = document.Name,
                Description = document.Description,
                ReceivedDate = document.ReceivedDate,
                SenderName = document.Sender!.Name,
                CaseTitle = document.Case!.Title,
                AssignedEmployeeName = document.AssignedEmployee != null ? document.AssignedEmployee.FullName : null,
                IsResolved = document.IsResolved,
                ResolvedDate = document.ResolvedDate,
                CreatedAt = document.CreatedAt,
                UpdatedAt = document.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<DocumentUpsertViewModel> GetCreateViewModelAsync()
    {
        return await BuildUpsertViewModelAsync(new DocumentUpsertViewModel());
    }

    public async Task<DocumentUpsertViewModel?> GetEditViewModelAsync(int id)
    {
        var document = await _documentRepository.GetByIdAsync(id);
        if (document is null)
        {
            return null;
        }

        var model = new DocumentUpsertViewModel
        {
            Id = document.Id,
            Number = document.Number,
            Name = document.Name,
            Description = document.Description,
            ReceivedDate = document.ReceivedDate,
            SenderId = document.SenderId,
            CaseId = document.CaseId,
            AssignedEmployeeId = document.AssignedEmployeeId,
            IsResolved = document.IsResolved,
            ResolvedDate = document.ResolvedDate
        };

        return await BuildUpsertViewModelAsync(model);
    }

    public async Task<(bool Success, List<string> Errors)> CreateAsync(DocumentUpsertViewModel model)
    {
        var errors = await ValidateDocumentModelAsync(model, true);
        if (errors.Count > 0)
        {
            return (false, errors);
        }

        var entity = new Document
        {
            Number = model.Number.Trim(),
            Name = model.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            ReceivedDate = model.ReceivedDate.Date,
            SenderId = model.SenderId,
            CaseId = model.CaseId,
            AssignedEmployeeId = model.AssignedEmployeeId,
            IsResolved = model.IsResolved,
            ResolvedDate = model.ResolvedDate?.Date,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _documentRepository.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        return (true, []);
    }

    public async Task<(bool Success, List<string> Errors)> UpdateAsync(DocumentUpsertViewModel model)
    {
        var document = await _documentRepository.GetByIdAsync(model.Id);
        if (document is null)
        {
            return (false, ["Nie znaleziono dokumentu."]);
        }

        var errors = await ValidateDocumentModelAsync(model, false);
        if (errors.Count > 0)
        {
            return (false, errors);
        }

        document.Number = model.Number.Trim();
        document.Name = model.Name.Trim();
        document.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        document.ReceivedDate = model.ReceivedDate.Date;
        document.SenderId = model.SenderId;
        document.CaseId = model.CaseId;
        document.AssignedEmployeeId = model.AssignedEmployeeId;
        document.IsResolved = model.IsResolved;
        document.ResolvedDate = model.ResolvedDate?.Date;
        document.UpdatedAt = DateTime.UtcNow;

        _documentRepository.Update(document);
        await _unitOfWork.SaveChangesAsync();

        return (true, []);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var document = await _documentRepository.GetByIdAsync(id);
        if (document is null)
        {
            return false;
        }

        _documentRepository.Remove(document);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<(bool Success, List<string> Errors)> MarkResolvedAsync(int id, DateTime resolvedDate)
    {
        var document = await _documentRepository.GetByIdAsync(id);
        if (document is null)
        {
            return (false, ["Nie znaleziono dokumentu."]);
        }

        if (!document.AssignedEmployeeId.HasValue)
        {
            return (false, ["Dokument musi mieć przypisanego pracownika, aby oznaczyć go jako załatwiony."]);
        }

        if (resolvedDate.Date < document.ReceivedDate.Date)
        {
            return (false, ["Data załatwienia nie może być wcześniejsza niż data wpływu."]);
        }

        document.IsResolved = true;
        document.ResolvedDate = resolvedDate.Date;
        document.UpdatedAt = DateTime.UtcNow;

        _documentRepository.Update(document);
        await _unitOfWork.SaveChangesAsync();

        return (true, []);
    }

    public async Task<IReadOnlyList<DocumentListItemViewModel>> GetResolvedReportAsync(DocumentFilterViewModel filters)
    {
        filters.IsResolved = true;
        return await BuildReportListAsync(filters);
    }

    public async Task<IReadOnlyList<DocumentListItemViewModel>> GetUnresolvedReportAsync(DocumentFilterViewModel filters)
    {
        filters.IsResolved = false;
        return await BuildReportListAsync(filters);
    }

    private async Task<IReadOnlyList<DocumentListItemViewModel>> BuildReportListAsync(DocumentFilterViewModel filters)
    {
        var query = ApplyDocumentFilters(
            _documentRepository.Query()
                .Include(document => document.Sender)
                .Include(document => document.Case)
                .Include(document => document.AssignedEmployee),
            filters);

        return await query
            .OrderByDescending(document => document.ReceivedDate)
            .Select(document => new DocumentListItemViewModel
            {
                Id = document.Id,
                Number = document.Number,
                Name = document.Name,
                SenderName = document.Sender!.Name,
                CaseTitle = document.Case!.Title,
                AssignedEmployeeName = document.AssignedEmployee != null ? document.AssignedEmployee.FullName : null,
                ReceivedDate = document.ReceivedDate,
                IsResolved = document.IsResolved,
                ResolvedDate = document.ResolvedDate
            })
            .ToListAsync();
    }

    private async Task<DocumentUpsertViewModel> BuildUpsertViewModelAsync(DocumentUpsertViewModel model)
    {
        model.Cases = await _caseRepository.Query()
            .OrderBy(@case => @case.Title)
            .Select(@case => new SelectOptionViewModel { Id = @case.Id, Name = @case.Title })
            .ToListAsync();

        model.Senders = await _senderRepository.Query()
            .OrderBy(sender => sender.Name)
            .Select(sender => new SelectOptionViewModel { Id = sender.Id, Name = sender.Name })
            .ToListAsync();

        model.Employees = await _employeeRepository.Query()
            .OrderBy(employee => employee.FullName)
            .Select(employee => new SelectOptionViewModel { Id = employee.Id, Name = employee.FullName })
            .ToListAsync();

        return model;
    }

    private async Task<List<string>> ValidateDocumentModelAsync(DocumentUpsertViewModel model, bool isNew)
    {
        var errors = new List<string>();

        if (await _documentRepository.ExistsByNumberAsync(model.Number.Trim(), isNew ? null : model.Id))
        {
            errors.Add("Numer dokumentu musi być unikalny.");
        }

        if (model.ReceivedDate.Date > DateTime.Today)
        {
            errors.Add("Data wpływu nie może być w przyszłości.");
        }

        if (model.ResolvedDate.HasValue && model.ResolvedDate.Value.Date < model.ReceivedDate.Date)
        {
            errors.Add("Data załatwienia nie może być wcześniejsza niż data wpływu.");
        }

        if (model.IsResolved)
        {
            if (!model.ResolvedDate.HasValue)
            {
                errors.Add("Dokument oznaczony jako załatwiony musi mieć datę załatwienia.");
            }

            if (!model.AssignedEmployeeId.HasValue)
            {
                errors.Add("Dokument oznaczony jako załatwiony musi mieć przypisanego pracownika.");
            }
        }

        var selectedCase = await _caseRepository.GetByIdAsync(model.CaseId);
        if (selectedCase is null)
        {
            errors.Add("Wybrana sprawa nie istnieje.");
        }
        else if (isNew && selectedCase.Status == CaseStatus.Closed)
        {
            errors.Add("Do sprawy zakończonej nie można dodać nowego dokumentu.");
        }

        if (await _senderRepository.GetByIdAsync(model.SenderId) is null)
        {
            errors.Add("Wybrany nadawca nie istnieje.");
        }

        if (model.AssignedEmployeeId.HasValue && await _employeeRepository.GetByIdAsync(model.AssignedEmployeeId.Value) is null)
        {
            errors.Add("Wybrany pracownik nie istnieje.");
        }

        return errors;
    }

    private static IQueryable<Document> ApplyDocumentFilters(IQueryable<Document> query, DocumentFilterViewModel filters)
    {
        if (!string.IsNullOrWhiteSpace(filters.Phrase))
        {
            var phrase = filters.Phrase.Trim().ToLower();
            query = query.Where(document =>
                document.Number.ToLower().Contains(phrase) ||
                document.Name.ToLower().Contains(phrase));
        }

        if (filters.CaseId.HasValue)
        {
            query = query.Where(document => document.CaseId == filters.CaseId.Value);
        }

        if (filters.AssignedEmployeeId.HasValue)
        {
            query = query.Where(document => document.AssignedEmployeeId == filters.AssignedEmployeeId.Value);
        }

        if (filters.IsResolved.HasValue)
        {
            query = query.Where(document => document.IsResolved == filters.IsResolved.Value);
        }

        if (filters.ReceivedFrom.HasValue)
        {
            var from = filters.ReceivedFrom.Value.Date;
            query = query.Where(document => document.ReceivedDate >= from);
        }

        if (filters.ReceivedTo.HasValue)
        {
            var to = filters.ReceivedTo.Value.Date;
            query = query.Where(document => document.ReceivedDate <= to);
        }

        return query;
    }

    private static IQueryable<Document> ApplySorting(IQueryable<Document> query, string sortBy, string sortDir)
    {
        var descending = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);

        return sortBy.ToLower() switch
        {
            "number" => descending ? query.OrderByDescending(document => document.Number) : query.OrderBy(document => document.Number),
            "name" => descending ? query.OrderByDescending(document => document.Name) : query.OrderBy(document => document.Name),
            "sender" => descending ? query.OrderByDescending(document => document.Sender!.Name) : query.OrderBy(document => document.Sender!.Name),
            "case" => descending ? query.OrderByDescending(document => document.Case!.Title) : query.OrderBy(document => document.Case!.Title),
            "status" => descending ? query.OrderByDescending(document => document.IsResolved) : query.OrderBy(document => document.IsResolved),
            _ => descending ? query.OrderByDescending(document => document.ReceivedDate) : query.OrderBy(document => document.ReceivedDate)
        };
    }
}
