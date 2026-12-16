namespace FieldFlow.Api.Dtos;

using FieldFlow.Api.Models;
using System.ComponentModel.DataAnnotations;

public class CreateWorkOrderRequest
{
    [Required, StringLength(200)]
    public required string Title { get; set; }
    public string? Description { get; set; }
    public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;
    public required int EquipmentId { get; set; }
    public int? AssignedTechnicianId { get; set; }
    public DateOnly? DueDate { get; set; }

}