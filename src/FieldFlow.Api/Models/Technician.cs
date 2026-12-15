namespace FieldFlow.Api.Models;

public enum Trade
{
    HVAC,
    Plumbing,
    Controls,
}

public class Technician
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public Trade Trade { get; set; }
    public bool IsActive { get; set; } = true;
}