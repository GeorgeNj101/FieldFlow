namespace FieldFlow.Tests;

using FieldFlow.Api.Import;


public class WorkOrderCsvReaderTests
{
    [Fact]
    public void Read_KeepsQuotedCommasAndBlankRows()
    {
        var csv = "Title,Description,Status,Priority,Equipment,Technician,DueDate\n"
        + "Leak repair,\"Pipe burst, flooding unit B\",new ,urgent,PUMP-4,Unknown Tech,2026-12-18\n"
        + "\n";
        var rows = new WorkOrderCsvReader().Read(new StringReader(csv));

        Assert.Equal(2, rows.Count);
        Assert.Equal(2, rows[0].RowNumber);
        Assert.Equal(3, rows[1].RowNumber);

        Assert.Equal("Pipe burst, flooding unit B", rows[0].Description);
    }
}
