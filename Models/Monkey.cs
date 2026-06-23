namespace BarrelMonkeyApi.Models;

/// <summary>
/// A Monkey belongs to exactly one Barrel (BarrelId is the foreign key).
/// </summary>
public class Monkey
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public Guid BarrelId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public record MonkeyCreateDto(string Name, Guid BarrelId);

public record MonkeyUpdateDto(string Name, Guid BarrelId);
