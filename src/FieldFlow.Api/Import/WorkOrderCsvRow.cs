namespace FieldFlow.Api.Import;

using CsvHelper.Configuration.Attributes;
using FieldFlow.Api.Models;

public class WorkOrderCsvRow
{
    [Ignore]
    public int RowNumber {get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Status { get; set; }
    public string? Priority { get; set; }
    public string? Equipment { get; set; }
    public string? Technician { get; set; }
    public string? DueDate { get; set; }
}