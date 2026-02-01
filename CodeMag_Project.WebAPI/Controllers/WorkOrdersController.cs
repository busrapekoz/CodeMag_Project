using Microsoft.AspNetCore.Mvc;
using CodeMag_Project.Infrastructure.Data;
using CodeMag_Project.Domain.Entities;
using CodeMag_Project.Application.Services;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class WorkOrdersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly WorkOrderService _workOrderService;
    private readonly ILogger<WorkOrdersController> _logger;

    public WorkOrdersController(
        AppDbContext context, 
        WorkOrderService workOrderService,
        ILogger<WorkOrdersController> logger)
    {
        _context = context;
        _workOrderService = workOrderService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> CreateWorkOrder(WorkOrder workOrder)
    {
        var product = await _context.Products.FindAsync(workOrder.ProductId);
        if (product == null)
        {
            _logger.LogWarning("İş emri oluşturulamadı - ürün bulunamadı | ProductId: {ProductId}", workOrder.ProductId);
            return BadRequest("Ürün bulunamadı.");
        }

        workOrder.Status = "Active";
        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync();

        await _workOrderService.ProcessWorkOrderAsync(workOrder, product.GTIN);

        _logger.LogInformation("İş emri oluşturuldu | WorkOrderId: {WorkOrderId}", workOrder.Id);
        return Ok(new { Message = "İş emri oluşturuldu ve seri numaraları üretildi.", WorkOrderId = workOrder.Id });
    }

    [HttpGet("{id}/details")]
    public async Task<IActionResult> GetWorkOrderDetails(int id)
    {
        var result = await _workOrderService.GetWorkOrderDetailsAsync(id);

        if (result == null)
        {
            _logger.LogWarning("İş emri bulunamadı | WorkOrderId: {WorkOrderId}", id);
            return NotFound($"{id} numaralı iş emri bulunamadı.");
        }

        return Ok(result);
    }

    [HttpPost("{id}/start-simulation")]
    public async Task<IActionResult> StartSimulation(int id)
    {
        // Global exception middleware hataları yakalayacak, burada try-catch gereksiz
        await _workOrderService.RunProductionSimulationAsync(id);
        return Ok($"{id} numaralı iş emri simülasyonu başarıyla tamamlandı.");
    }
}