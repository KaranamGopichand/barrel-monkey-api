using BarrelMonkeyApi.Models;

namespace BarrelMonkeyApi.Storage;

public class BarrelRepository
{
    private readonly JsonFileStore<Barrel> _store;
    private readonly ILogger<BarrelRepository> _logger;

    public BarrelRepository(ILogger<BarrelRepository> logger)
    {
        _logger = logger;
        _store = new JsonFileStore<Barrel>("barrels.json");
    }

    public List<Barrel> GetAll() => _store.ReadAll();

    public Barrel? GetById(Guid id) => _store.ReadAll().FirstOrDefault(b => b.Id == id);

    public bool Exists(Guid id) => _store.ReadAll().Any(b => b.Id == id);

    public Barrel Add(Barrel barrel)
    {
        var items = _store.ReadAll();
        items.Add(barrel);
        _store.WriteAll(items);
        _logger.LogInformation("Barrel created: {Id} ({Name})", barrel.Id, barrel.Name);
        return barrel;
    }

    public bool Update(Guid id, Barrel updated)
    {
        var items = _store.ReadAll();
        var idx = items.FindIndex(b => b.Id == id);
        if (idx == -1)
        {
            return false;
        }

        updated.Id = id;
        updated.CreatedAt = items[idx].CreatedAt;
        items[idx] = updated;
        _store.WriteAll(items);
        _logger.LogInformation("Barrel updated: {Id}", id);
        return true;
    }

    public bool Delete(Guid id)
    {
        var items = _store.ReadAll();
        var removed = items.RemoveAll(b => b.Id == id);
        if (removed == 0)
        {
            return false;
        }

        _store.WriteAll(items);
        _logger.LogInformation("Barrel deleted: {Id}", id);
        return true;
    }
}
