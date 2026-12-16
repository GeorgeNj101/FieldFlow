namespace FieldFlow.Api.Import;

public record ImportSummary(int ImportedCount, int SkippedCount, List<SkippedRow> Skipped);
