using VikingsValhalla.Models;

namespace VikingsValhalla.Data;

public class VikingsRepository : IVikingsRepository
{
    private readonly List<Viking> _vikings;
    private int _nextId;

    public VikingsRepository()
    {
        _nextId = 1;
        _vikings = new List<Viking>
        {
            new Viking
            {
                Id = _nextId++,
                Nombre = "Ragnar Lothbrok",
                NumeroBatallasGanadas = 95,
                AniosServicio = 25,
                SacrificiosADioses = true,
                HazañaEspecial = true,
                ArmaFavorita = "Hacha",
                NivelHonor = NivelHonor.Alto,
                CausaMuerteGloriosa = "Batalla en campo abierto",
                CategoriaDios = CategoriaDios.GuerrerosDeThor
            },
            new Viking
            {
                Id = _nextId++,
                Nombre = "Lagertha",
                NumeroBatallasGanadas = 65,
                AniosServicio = 18,
                SacrificiosADioses = true,
                HazañaEspecial = false,
                ArmaFavorita = "Espada",
                NivelHonor = NivelHonor.Alto,
                CausaMuerteGloriosa = "Duelo uno contra uno",
                CategoriaDios = CategoriaDios.GuerrerosDeFreyja
            },
            new Viking
            {
                Id = _nextId++,
                Nombre = "Bjorn Ironside",
                NumeroBatallasGanadas = 45,
                AniosServicio = 15,
                SacrificiosADioses = false,
                HazañaEspecial = true,
                ArmaFavorita = "Martillo",
                NivelHonor = NivelHonor.Medio,
                CausaMuerteGloriosa = "Protegiendo su aldea",
                CategoriaDios = CategoriaDios.GuerrerosDeFreyja
            },
            new Viking
            {
                Id = _nextId++,
                Nombre = "Floki",
                NumeroBatallasGanadas = 20,
                AniosServicio = 22,
                SacrificiosADioses = true,
                HazañaEspecial = false,
                ArmaFavorita = "Hacha",
                NivelHonor = NivelHonor.Medio,
                CausaMuerteGloriosa = "En el mar",
                CategoriaDios = CategoriaDios.GuerrerosDeOdin
            },
            new Viking
            {
                Id = _nextId++,
                Nombre = "Rollo",
                NumeroBatallasGanadas = 10,
                AniosServicio = 8,
                SacrificiosADioses = false,
                HazañaEspecial = false,
                ArmaFavorita = "Espada",
                NivelHonor = NivelHonor.Bajo,
                CausaMuerteGloriosa = "Emboscada",
                CategoriaDios = CategoriaDios.GuerrerosDeThor
            }
        };
    }

    public Task<IEnumerable<Viking>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<Viking>>(_vikings);
    }

    public Task<Viking?> GetByIdAsync(int id)
    {
        var viking = _vikings.FirstOrDefault(v => v.Id == id);
        return Task.FromResult(viking);
    }

    public Task<Viking> CreateAsync(Viking viking)
    {
        viking.Id = _nextId++;
        _vikings.Add(viking);
        return Task.FromResult(viking);
    }

    public Task<Viking?> UpdateAsync(int id, Viking viking)
    {
        var existingViking = _vikings.FirstOrDefault(v => v.Id == id);
        if (existingViking == null)
        {
            return Task.FromResult<Viking?>(null);
        }

        existingViking.Nombre = viking.Nombre;
        existingViking.NumeroBatallasGanadas = viking.NumeroBatallasGanadas;
        existingViking.AniosServicio = viking.AniosServicio;
        existingViking.SacrificiosADioses = viking.SacrificiosADioses;
        existingViking.HazañaEspecial = viking.HazañaEspecial;
        existingViking.ArmaFavorita = viking.ArmaFavorita;
        existingViking.NivelHonor = viking.NivelHonor;
        existingViking.CausaMuerteGloriosa = viking.CausaMuerteGloriosa;

        return Task.FromResult<Viking?>(existingViking);
    }

    public Task<bool> DeleteAsync(int id)
    {
        var viking = _vikings.FirstOrDefault(v => v.Id == id);
        if (viking == null)
        {
            return Task.FromResult(false);
        }

        _vikings.Remove(viking);
        return Task.FromResult(true);
    }
}