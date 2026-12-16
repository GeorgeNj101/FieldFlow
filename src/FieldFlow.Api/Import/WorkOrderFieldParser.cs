namespace FieldFlow.Api.Import;

using System.Globalization;
using FieldFlow.Api.Models;

public static class WorkOrderFieldParser
{
    public static WorkOrderStatus? ParseStatus(string? str)
    {
        return (str ?? "").Trim().ToLowerInvariant() switch
        {
            "" or "new" => WorkOrderStatus.New,
            "scheduled" => WorkOrderStatus.Scheduled,
            "in progress" or "inprogress" or "ip" => WorkOrderStatus.InProgress,
            "complete" or "completed" => WorkOrderStatus.Complete,
            _ => null
        };
        
    }

    private static readonly string[] DateFormats = ["yyyy-MM-dd", "M/d/yyyy", "yyyy/MM/dd", "d-MMM-yyyy"];

    public static WorkOrderPriority? ParsePriority(string? str)
    {
        return (str ?? "").Trim().ToLowerInvariant() switch
        {
            "" or "medium" or "med" => WorkOrderPriority.Medium,
            "low" => WorkOrderPriority.Low,
            "high" => WorkOrderPriority.High,
            _ => null
        };
    }

    public static bool TryParseDueDate(string? str, out DateOnly? date)
    {
        date = null;
        if (string.IsNullOrWhiteSpace(str)) return true;

        if (!DateOnly.TryParseExact(str.Trim(), DateFormats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            return false;
        }

        date = parsed;
        return true;
    }
}