namespace SmartMess.Application.Services.Interfaces.Bazar;

public interface IBazarService
{
    Task<BazarListDto> ListAsync(BazarQuery query);
    Task<BazarDto> GetAsync(int id);
    Task<BazarDto> CreateAsync(BazarRequest request);
    Task<BazarDto> UpdateAsync(int id, BazarRequest request);
    Task DeleteAsync(int id, string? reason);
}
