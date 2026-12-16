using FieldFlow.Api.Models;

namespace FieldFlow.Api.Import;

public record SkippedRow(int RowNumber, List<string> Reasons);

public record TransformResult(
    List<WorkOrder> Valid,
    List<SkippedRow> Skipped
);