using Microsoft.EntityFrameworkCore;
using Projekt.Models.Entities;
using Projekt.Models.ViewModels;
using Projekt.Repositories.Interfaces;
using Projekt.Services.Interfaces;

namespace Projekt.Services.Implementations;

public class SenderManagementService : ISenderManagementService
{
    private readonly ISenderRepository _senderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SenderManagementService(ISenderRepository senderRepository, IUnitOfWork unitOfWork)
    {
        _senderRepository = senderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<SenderListItemViewModel>> GetAllAsync()
    {
        return await _senderRepository.Query()
            .OrderBy(sender => sender.Name)
            .Select(sender => new SenderListItemViewModel
            {
                Id = sender.Id,
                Name = sender.Name,
                Address = sender.Address,
                Email = sender.Email,
                Phone = sender.Phone
            })
            .ToListAsync();
    }

    public async Task<(bool Success, List<string> Errors)> CreateAsync(SenderCreateViewModel model)
    {
        var exists = await _senderRepository.Query().AnyAsync(sender => sender.Name == model.Name.Trim());
        if (exists)
        {
            return (false, ["Nadawca o podanej nazwie już istnieje."]);
        }

        var sender = new Sender
        {
            Name = model.Name.Trim(),
            Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim(),
            Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
            Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim()
        };

        await _senderRepository.AddAsync(sender);
        await _unitOfWork.SaveChangesAsync();

        return (true, []);
    }
}
