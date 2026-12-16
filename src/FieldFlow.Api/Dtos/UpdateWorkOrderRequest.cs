namespace FieldFlow.Api.Dtos;

using FieldFlow.Api.Models;
public class UpdateWorkOrderRequest : CreateWorkOrderRequest
{
    public required WorkOrderStatus Status { get; set; }
}