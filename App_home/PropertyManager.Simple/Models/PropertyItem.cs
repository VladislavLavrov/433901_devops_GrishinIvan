namespace PropertyManager.Simple.Models;

public class PropertyItem
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public decimal Cost { get; set; }
}
