using System.Data;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace FieldFlow.Api.Import;

public class WorkOrderCsvReader
{
    public List<WorkOrderCsvRow> Read(TextReader textReader)
    {
        List<WorkOrderCsvRow> rows = new List<WorkOrderCsvRow>();
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            IgnoreBlankLines = false,
            MissingFieldFound = null
        };

        using var csv = new CsvReader(textReader, config);

        foreach (var row in csv.GetRecords<WorkOrderCsvRow>())
        {
            row.RowNumber = csv.Parser.RawRow;
            rows.Add(row);
        }

        return rows;
    }
}