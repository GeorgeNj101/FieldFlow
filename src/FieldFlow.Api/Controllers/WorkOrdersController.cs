namespace FieldFlow.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FieldFlow.Api.Data;
using FieldFlow.Api.Models;
using FieldFlow.Api.Dtos;

[ApiController]
[Route("api/workorders")]
public class WorkOrdersController : ControllerBase
{
    private readonly FieldFlowDbContext _context;

    public WorkOrdersController(FieldFlowDbContext context)
    {
        _context = context;
    }

    [HttpGet] // GET: api/workorders
    public async Task<ActionResult<List<WorkOrder>>> GetAll()
    {
        return await _context.WorkOrders
            .Include(w => w.AssignedTechnician)
            .Include(w => w.Equipment)
            .AsNoTracking()
            .ToListAsync();
    }

    [HttpGet("{id}")] // GET: api/workorders/{id}
    public async Task<ActionResult<WorkOrder>> GetById(int id)
    {
        var workOrder = await _context.WorkOrders
            .Include(w => w.AssignedTechnician)
            .Include(w => w.Equipment)
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == id);
        if (workOrder == null)
        {
            return NotFound();
        }

        return workOrder;
    }

    [HttpPost] // POST: api/workorders
    public async Task<ActionResult<WorkOrder>> Create(CreateWorkOrderRequest request)
    {
        if (request.AssignedTechnicianId != null && !await _context.Technicians.AnyAsync(t => t.Id == request.AssignedTechnicianId && t.IsActive))
        {
            return BadRequest($"Technician with ID {request.AssignedTechnicianId} does not exist or is not active.");
        }
        if (!await _context.Equipment.AnyAsync(e => e.Id == request.EquipmentId))
        {
            return BadRequest($"Equipment with ID {request.EquipmentId} does not exist.");
        }

        var workOrder = new WorkOrder
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            EquipmentId = request.EquipmentId,
            AssignedTechnicianId = request.AssignedTechnicianId,
            DueDate = request.DueDate,
        };

        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = workOrder.Id }, workOrder);
    }

    [HttpPut("{id}")] // PUT: api/workorders/{id}
    public async Task<IActionResult> Update(int id, UpdateWorkOrderRequest request)
    {
        var workOrder = await _context.WorkOrders.FindAsync(id);
        if (workOrder == null)
        {
            return NotFound();
        }

        if (request.AssignedTechnicianId != null && !await _context.Technicians.AnyAsync(t => t.Id == request.AssignedTechnicianId && t.IsActive))
        {
            return BadRequest($"Technician with ID {request.AssignedTechnicianId} does not exist or is not active.");
        }
        if (!await _context.Equipment.AnyAsync(e => e.Id == request.EquipmentId))
        {
            return BadRequest($"Equipment with ID {request.EquipmentId} does not exist.");
        }

        workOrder.Title = request.Title;
        workOrder.Description = request.Description;
        workOrder.Priority = request.Priority;
        workOrder.Status = request.Status;
        workOrder.EquipmentId = request.EquipmentId;
        workOrder.AssignedTechnicianId = request.AssignedTechnicianId;
        workOrder.DueDate = request.DueDate;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")] // DELETE: api/workorders/{id}
    public async Task<IActionResult> Delete(int id)
    {
        var workOrder = await _context.WorkOrders.FindAsync(id);
        if (workOrder == null)
        {
            return NotFound();
        }
        _context.WorkOrders.Remove(workOrder);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}