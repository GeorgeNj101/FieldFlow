namespace FieldFlow.Tests;

using FieldFlow.Api.Import;
using FieldFlow.Api.Models;

public class WorkOrderFieldParserTests
{
    [Theory]
    [InlineData("in progress", WorkOrderStatus.InProgress)]
    [InlineData("In Progress", WorkOrderStatus.InProgress)]
    [InlineData("inprogress", WorkOrderStatus.InProgress)]
    [InlineData("IP", WorkOrderStatus.InProgress)]
    [InlineData("SCHEDULED", WorkOrderStatus.Scheduled)]
    [InlineData("complete", WorkOrderStatus.Complete)]
    [InlineData("Completed", WorkOrderStatus.Complete)]
    [InlineData("new ", WorkOrderStatus.New)]
    [InlineData("", WorkOrderStatus.New)]
    [InlineData(null, WorkOrderStatus.New)]
    [InlineData("unknown", null)]
    public void ParseStatus_HandlesMessyText(string? text, WorkOrderStatus? expected)
    {
        Assert.Equal(expected, WorkOrderFieldParser.ParseStatus(text));
    }

    [Theory]
    [InlineData("HIGH", WorkOrderPriority.High)]
    [InlineData(" low ", WorkOrderPriority.Low)]
    [InlineData("Medium", WorkOrderPriority.Medium)]
    [InlineData("med", WorkOrderPriority.Medium)]
    [InlineData("", WorkOrderPriority.Medium)]
    [InlineData(null, WorkOrderPriority.Medium)]
    [InlineData("urgent", null)]
    public void ParsePriority_HandlesMessyText(string? text, WorkOrderPriority? expected)
    {
        Assert.Equal(expected, WorkOrderFieldParser.ParsePriority(text));
    }

    [Theory]
    [InlineData("2026-12-20")]
    [InlineData("2026/12/20")]
    [InlineData("12/20/2026")]
    [InlineData("20-Dec-2026")]
    [InlineData(" 2026-12-20 ")]
    public void TryParseDueDate_AcceptsKnownFormats(string text)
    {
        Assert.True(WorkOrderFieldParser.TryParseDueDate(text, out var date));
        Assert.Equal(new DateOnly(2026, 12, 20), date);
    }

    [Fact]
    public void TryParseDueDate_ReadsSlashDatesAsMonthFirst()
    {
        Assert.True(WorkOrderFieldParser.TryParseDueDate("3/4/2026", out var date));
        Assert.Equal(new DateOnly(2026, 3, 4), date);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void TryParseDueDate_AllowsBlank(string? text)
    {
        Assert.True(WorkOrderFieldParser.TryParseDueDate(text, out var date));
        Assert.Null(date);
    }

    [Theory]
    [InlineData("2026-13-40")]
    [InlineData("next Tuesday")]
    public void TryParseDueDate_RejectsInvalidDates(string text)
    {
        Assert.False(WorkOrderFieldParser.TryParseDueDate(text, out var date));
        Assert.Null(date);
    }
}
