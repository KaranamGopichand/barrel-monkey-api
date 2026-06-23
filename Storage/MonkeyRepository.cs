using BarrelMonkeyApi.Models;

namespace BarrelMonkeyApi.Storage;

public class MonkeyRepository
{
    private readonly JsonFileStore<Monkey> _store;
    private readonly ILogger<MonkeyRepository> _logger;

    public MonkeyRepository(ILogger<MonkeyRepository> logger)
    {
        _logger = logger;
        _store = new JsonFileStore<Monkey>("monkeys.json");
    }

    public List<Monkey> GetAll() => _store.ReadAll();

    public Monkey? GetById(Guid id) => _store.ReadAll().FirstOrDefault(m => m.Id == id);

    public List<Monkey> GetByBarrelId(Guid barrelId) =>
        _store.ReadAll().Where(m => m.BarrelId == barrelId).ToList();

    public Monkey Add(Monkey monkey)
    {
        var items = _store.ReadAll();
        items.Add(monkey);
        _store.WriteAll(items);
        _logger.LogInformation("Monkey created: {Id} ({Name}) in barrel {BarrelId}", monkey.Id, monkey.Name, monkey.BarrelId);
        return monkey;
    }

    public bool Update(Guid id, Monkey updated)
    {
        var items = _store.ReadAll();
        var idx = items.FindIndex(m => m.Id == id);
        if (idx == -1)
        {
            return false;
        }

        updated.Id = id;
        updated.CreatedAt = items[idx].CreatedAt;
        items[idx] = updated;
        _store.WriteAll(items);
        _logger.LogInformation("Monkey updated: {Id}", id);
        return true;
    }

    public bool Delete(Guid id)
    {
        var items = _store.ReadAll();
        var removed = items.RemoveAll(m => m.Id == id);
        if (removed == 0)
        {
            return false;
        }

        _store.WriteAll(items);
        _logger.LogInformation("Monkey deleted: {Id}", id);
        return true;
    }

    /// <summary>
    /// Cascade-delete helper: removes every monkey that belongs to a given barrel.
    /// Used when a barrel itself is deleted.
    /// </summary>
    public void DeleteByBarrelId(Guid barrelId)
    {
        var items = _store.ReadAll();
        var removed = items.RemoveAll(m => m.BarrelId == barrelId);
        if (removed > 0)
        {
            _store.WriteAll(items);
            _logger.LogInformation("Deleted {Count} monkey(s) belonging to barrel {BarrelId}", removed, barrelId);
        }
    }
}
