using VikingsValhalla.Models;

namespace VikingsValhalla.Data;

public interface IVikingsRepository
{
    Task<IEnumerable<Viking>> GetAllAsync();
    Task<Viking?> GetByIdAsync(int id);
    Task<Viking> CreateAsync(Viking viking);
    Task<Viking?> UpdateAsync(int id, Viking viking);
    Task<bool> DeleteAsync(int id);
}