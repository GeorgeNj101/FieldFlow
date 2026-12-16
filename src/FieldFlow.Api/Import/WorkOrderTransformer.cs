using FieldFlow.Api.Models;
using System.Globalization;

namespace FieldFlow.Api.Import;

public class WorkOrderTransformer
{
    public TransformResult Transform(
        List<WorkOrderCsvRow> rows,
        IReadOnlyDictionary<string, int> equipmentIds,
        IReadOnlyDictionary<string, int> technicianIds)
    {
        var valid = new List<WorkOrder>();
        var skipped = new List<SkippedRow>();

        foreach (var row in rows)
        {
            // 1. Check if all seven columns are blank
            if (string.IsNullOrWhiteSpace(row.Title) &&
                string.IsNullOrWhiteSpace(row.Description) &&
                string.IsNullOrWhiteSpace(row.Status) &&
                string.IsNullOrWhiteSpace(row.Priority) &&
                string.IsNullOrWhiteSpace(row.Equipment) &&
                string.IsNullOrWhiteSpace(row.Technician) &&
                string.IsNullOrWhiteSpace(row.DueDate))
            {
                skipped.Add(new SkippedRow(
                    row.RowNumber,
                    new List<string> { "Row is blank" }
                ));

                continue;
            }

            // 2. Collect validation errors
            var reasons = new List<string>();

            var title = (row.Title ?? "").Trim();
            var description = (row.Description ?? "").Trim();
            var statusText = (row.Status ?? "").Trim();
            var priorityText = (row.Priority ?? "").Trim();
            var equipment = (row.Equipment ?? "").Trim();
            var technician = (row.Technician ?? "").Trim();
            var dueDateText = (row.DueDate ?? "").Trim();

            // 3. Validate title
            if (string.IsNullOrWhiteSpace(title))
                reasons.Add("Title is missing");

            if (title.Length > 200)
                reasons.Add("Title is longer than 200 characters");

            // 4. Validate status
            var status = WorkOrderFieldParser.ParseStatus(statusText);

            if (status is null)
                reasons.Add($"Unknown status '{statusText}'");

            // 5. Validate priority
            var priority = WorkOrderFieldParser.ParsePriority(priorityText);

            if (priority is null)
                reasons.Add($"Unknown priority '{priorityText}'");

            // 6. Validate due date
            DateOnly? dueDate = null;


            if (!WorkOrderFieldParser.TryParseDueDate(dueDateText, out var parsedDueDate))
            {
                reasons.Add($"Invalid due date '{dueDateText}'");
            }
            else
            {
                dueDate = parsedDueDate;
            }

            // 7. Validate equipment
            var equipmentId = 0;

            if (string.IsNullOrWhiteSpace(equipment) ||
                !equipmentIds.TryGetValue(equipment, out equipmentId))
            {
                reasons.Add($"Unknown equipment '{equipment}'");
            }

            // 8. Validate technician (optional)
            int? technicianId = null;

            if (!string.IsNullOrWhiteSpace(technician))
            {
                if (technicianIds.TryGetValue(technician, out var foundTechnicianId))
                {
                    technicianId = foundTechnicianId;
                }
                else
                {
                    reasons.Add($"Unknown technician '{technician}'");
                }
            }

            // 9. Skip invalid rows
            if (reasons.Count > 0)
            {
                skipped.Add(new SkippedRow(row.RowNumber, reasons));
                continue;
            }

            // 10. Build valid WorkOrder
            valid.Add(new WorkOrder
            {
                Title = title,
                Description = string.IsNullOrWhiteSpace(description) ? null : description,
                Status = status!.Value,
                Priority = priority!.Value,
                EquipmentId = equipmentId,
                AssignedTechnicianId = technicianId,
                DueDate = dueDate
            });
        }

        return new TransformResult(valid, skipped);
    }
}