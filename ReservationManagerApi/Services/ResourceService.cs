using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ReservationManagerApi.Common.Exceptions;
using ReservationManagerApi.Data;
using ReservationManagerApi.Dtos.Requests;
using ReservationManagerApi.Dtos.Responses;
using ReservationManagerApi.Models;
using ReservationManagerApi.Services.Interfaces;

namespace ReservationManagerApi.Services;

/// <summary>
/// リソース（予約対象）の CRUD
/// </summary>
public class ResourceService : IResourceService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public ResourceService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ResourceResponse>> GetActiveResourcesAsync()
    {
        var resources = await _context.Resources
            .Where(r => r.IsActive)
            .OrderBy(r => r.Name)
            .ToListAsync();

        return _mapper.Map<IReadOnlyList<ResourceResponse>>(resources);
    }

    public async Task<ResourceResponse> CreateAsync(CreateResourceRequest request)
    {
        var resource = new Resource
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Resources.Add(resource);
        await _context.SaveChangesAsync();

        return _mapper.Map<ResourceResponse>(resource);
    }

    public async Task<ResourceResponse> UpdateAsync(Guid id, UpdateResourceRequest request)
    {
        var resource = await _context.Resources.FindAsync(id);
        if (resource == null)
        {
            throw new NotFoundException("リソースが見つかりません。");
        }

        resource.Name = request.Name;
        resource.Description = request.Description;
        resource.IsActive = request.IsActive;
        resource.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return _mapper.Map<ResourceResponse>(resource);
    }

    public async Task DeleteAsync(Guid id)
    {
        var resource = await _context.Resources.FindAsync(id);
        if (resource == null)
        {
            throw new NotFoundException("リソースが見つかりません。");
        }

        // 将来の予約がある場合は削除せず無効化を推奨するが、ここでは物理削除
        _context.Resources.Remove(resource);
        await _context.SaveChangesAsync();
    }
}
