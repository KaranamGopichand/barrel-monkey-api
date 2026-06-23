namespace BarrelMonkeyApi.Models;

/// <summary>
/// A Barrel can contain many Monkeys (one-to-many relationship).
/// </summary>
public class Barrel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public record BarrelCreateDto(string Name, int Capacity);

public record BarrelUpdateDto(string Name, int Capacity);
