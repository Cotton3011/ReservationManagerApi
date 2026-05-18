using ReservationManagerApi.Dtos.Requests;
using ReservationManagerApi.Dtos.Responses;

namespace ReservationManagerApi.Services.Interfaces;

/// <summary>リソース管理サービス</summary>
public interface IResourceService
{
    Task<IReadOnlyList<ResourceResponse>> GetActiveResourcesAsync();

    Task<ResourceResponse> CreateAsync(CreateResourceRequest request);

    Task<ResourceResponse> UpdateAsync(Guid id, UpdateResourceRequest request);

    Task DeleteAsync(Guid id);
}
