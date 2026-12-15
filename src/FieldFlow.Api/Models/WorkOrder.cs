namespace FieldFlow.Api.Models;
public enum WorkOrderStatus
{
    New,
    Scheduled,
    InProgress,
    Complete,
}

public enum WorkOrderPriority
{
    Low,
    Medium,
    High,
}
public class WorkOrder
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public WorkOrderStatus Status { get; set; } = WorkOrderStatus.New;
    public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateOnly? DueDate { get; set; }

    public required int EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }
    public int? AssignedTechnicianId { get; set; }
    public Technician? AssignedTechnician { get; set; } = null;

}