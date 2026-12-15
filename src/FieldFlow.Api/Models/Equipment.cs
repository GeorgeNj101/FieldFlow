namespace FieldFlow.Api.Models;

public class Equipment
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Location { get; set; }
    public string? Model { get; set; }

}