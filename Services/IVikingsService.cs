using VikingsValhalla.Models;

namespace VikingsValhalla.Services;

public interface IVikingsService
{
    Task<IEnumerable<Viking>> GetAllVikingsAsync();
    Task<Viking?> GetVikingByIdAsync(int id);
    Task<Viking> CreateVikingAsync(Viking viking);
    Task<Viking?> UpdateVikingAsync(int id, Viking viking);
    Task<bool> DeleteVikingAsync(int id);
}