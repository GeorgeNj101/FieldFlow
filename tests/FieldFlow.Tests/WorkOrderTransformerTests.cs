namespace FieldFlow.Tests;

using FieldFlow.Api.Import;
using FieldFlow.Api.Models;

public class WorkOrderTransformerTests
{
    // Case-insensitive, like the lookups the load step will build from the database.
    private static readonly Dictionary<string, int> EquipmentIds = new(StringComparer.OrdinalIgnoreCase)
    {
        ["RTU-1"] = 1, ["Boiler-2"] = 2, ["TSTAT-9"] = 3, ["AHU-3"] = 4, ["CTRL-7"] = 5
    };

    private static readonly Dictionary<string, int> TechnicianIds = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Maria Lopez"] = 10, ["James Carter"] = 11
    };

    private static TransformResult Transform(params WorkOrderCsvRow[] rows) =>
        new WorkOrderTransformer().Transform(rows.ToList(), EquipmentIds, TechnicianIds);

    /// <summary>A row that passes every check. Each test changes only what it is about.</summary>
    private static WorkOrderCsvRow ValidRow() => new()
    {
        RowNumber = 2,
        Title = "Replace compressor",
        Description = "Not cooling",
        Status = "Scheduled",
        Priority = "High",
        Equipment = "RTU-1",
        Technician = "Maria Lopez",
        DueDate = "2026-12-20"
    };

    private static void AssertSkipped(WorkOrderCsvRow row, params string[] reasons)
    {
        var result = Transform(row);

        Assert.Empty(result.Valid);
        var skipped = Assert.Single(result.Skipped);
        Assert.Equal(row.RowNumber, skipped.RowNumber);
        Assert.Equal(reasons, skipped.Reasons);
    }

    [Fact]
    public void ValidRow_BecomesWorkOrder()
    {
        var result = Transform(ValidRow());

        Assert.Empty(result.Skipped);
        var order = Assert.Single(result.Valid);
        Assert.Equal("Replace compressor", order.Title);
        Assert.Equal("Not cooling", order.Description);
        Assert.Equal(WorkOrderStatus.Scheduled, order.Status);
        Assert.Equal(WorkOrderPriority.High, order.Priority);
        Assert.Equal(1, order.EquipmentId);
        Assert.Equal(10, order.AssignedTechnicianId);
        Assert.Equal(new DateOnly(2026, 12, 20), order.DueDate);
    }

    [Fact]
    public void MessyText_IsCleaned()
    {
        var row = ValidRow();
        row.Title = "  Annual inspection ";
        row.Status = "IP";
        row.Priority = "med";
        row.Equipment = "BOILER-2";
        row.Technician = " James Carter ";
        row.DueDate = "12/22/2026";

        var order = Assert.Single(Transform(row).Valid);

        Assert.Equal("Annual inspection", order.Title);
        Assert.Equal(WorkOrderStatus.InProgress, order.Status);
        Assert.Equal(WorkOrderPriority.Medium, order.Priority);
        Assert.Equal(2, order.EquipmentId);
        Assert.Equal(11, order.AssignedTechnicianId);
        Assert.Equal(new DateOnly(2026, 12, 22), order.DueDate);
    }

    [Fact]
    public void BlankOptionalFields_UseDefaults()
    {
        var row = ValidRow();
        row.Description = "";
        row.Status = "";
        row.Priority = "";
        row.Technician = "";
        row.DueDate = "";

        var order = Assert.Single(Transform(row).Valid);

        Assert.Null(order.Description);
        Assert.Equal(WorkOrderStatus.New, order.Status);
        Assert.Equal(WorkOrderPriority.Medium, order.Priority);
        Assert.Null(order.AssignedTechnicianId);
        Assert.Null(order.DueDate);
    }

    [Fact]
    public void BlankRow_IsSkippedWithOneReason() =>
        AssertSkipped(new WorkOrderCsvRow { RowNumber = 8, Title = "" }, "Row is blank");

    [Fact]
    public void MissingTitle_IsSkipped()
    {
        var row = ValidRow();
        row.Title = "  ";
        AssertSkipped(row, "Title is missing");
    }

    [Fact]
    public void Title_CanBe200CharactersButNot201()
    {
        var row = ValidRow();
        row.Title = new string('x', 200);
        Assert.Single(Transform(row).Valid);

        row.Title = new string('x', 201);
        AssertSkipped(row, "Title is longer than 200 characters");
    }

    [Theory]
    [InlineData("unknown")]
    [InlineData("2")]
    public void UnknownStatus_IsSkipped(string status)
    {
        var row = ValidRow();
        row.Status = status;
        AssertSkipped(row, $"Unknown status '{status}'");
    }

    [Fact]
    public void InvalidDate_IsSkipped()
    {
        var row = ValidRow();
        row.DueDate = "2026-13-40";
        AssertSkipped(row, "Invalid due date '2026-13-40'");
    }

    [Fact]
    public void MissingEquipment_IsSkipped()
    {
        var row = ValidRow();
        row.Equipment = "";
        AssertSkipped(row, "Unknown equipment ''");
    }

    [Fact]
    public void RowWithSeveralProblems_ReportsAllOfThem()
    {
        var row = ValidRow();
        row.Priority = "urgent";
        row.Equipment = "PUMP-4";
        row.Technician = "Unknown Tech";
        AssertSkipped(row,
            "Unknown priority 'urgent'",
            "Unknown equipment 'PUMP-4'",
            "Unknown technician 'Unknown Tech'");
    }

    [Fact]
    public void SampleFile_Imports7RowsAndSkips5()
    {
        using var file = File.OpenText(Path.Combine(AppContext.BaseDirectory, "sample-workorders-csv.csv"));
        var rows = new WorkOrderCsvReader().Read(file);

        var result = Transform(rows.ToArray());

        Assert.Equal([5, 6, 8, 9, 10], result.Skipped.Select(s => s.RowNumber));
        Assert.Equal(7, result.Valid.Count);
    }
}
