using VikingsValhalla.Data;
using VikingsValhalla.Models;

namespace VikingsValhalla.Services;

public class VikingsService : IVikingsService
{
    private readonly IVikingsRepository _repository;

    public VikingsService(IVikingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Viking>> GetAllVikingsAsync()
    {
        var vikings = await _repository.GetAllAsync();
        foreach (var viking in vikings)
        {
            CalculateVikingStats(viking);
        }
        return vikings;
    }

    public async Task<Viking?> GetVikingByIdAsync(int id)
    {
        var viking = await _repository.GetByIdAsync(id);
        if (viking != null)
        {
            CalculateVikingStats(viking);
        }
        return viking;
    }

    public async Task<Viking> CreateVikingAsync(Viking viking)
    {
        CalculateVikingStats(viking);
        return await _repository.CreateAsync(viking);
    }

    public async Task<Viking?> UpdateVikingAsync(int id, Viking viking)
    {
        CalculateVikingStats(viking);
        return await _repository.UpdateAsync(id, viking);
    }

    public async Task<bool> DeleteVikingAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    private void CalculateVikingStats(Viking viking)
    {
        // Calcular Puntaje Total
        viking.PuntajeTotal = (viking.NumeroBatallasGanadas * 2) +
                              (viking.AniosServicio * 5) +
                              (viking.SacrificiosADioses ? 50 : 0) +
                              (viking.HazañaEspecial ? 100 : 0);

        // Clasificar al vikingo
        if (viking.PuntajeTotal > 300 && viking.NumeroBatallasGanadas > 80)
        {
            viking.Categoria = "Campeón del Valhalla";
            viking.Aprobado = true;
        }
        else if (viking.PuntajeTotal >= 200 && viking.PuntajeTotal <= 300 && viking.SacrificiosADioses)
        {
            viking.Categoria = "Héroe Legendario";
            viking.Aprobado = true;
        }
        else if (viking.PuntajeTotal >= 100 && viking.PuntajeTotal <= 200 && viking.NumeroBatallasGanadas >= 30)
        {
            viking.Categoria = "Guerrero Valiente";
            viking.Aprobado = true;
        }
        else if (viking.AniosServicio >= 20 || viking.HazañaEspecial)
        {
            viking.Categoria = "Veterano Valeroso";
            viking.Aprobado = true;
        }
        else
        {
            viking.Categoria = "Destino Desconocido";
            viking.Aprobado = false;
        }
    }
}