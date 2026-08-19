using Frozza.BuildingBlocks.Abstractions;
using Frozza.Modules.Finance.Domain.Entities;
using Frozza.Platform.Audit;
using Frozza.Platform.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Frozza.Modules.Finance.Api;

[ApiController]
[Authorize]
[Route("api/finance/invoices")]
public class InvoicesController : ControllerBase
{
    private readonly IWorkflowEngine _workflow;
    private readonly IAuditService _audit;
    private readonly ITenantContext _tenant;

    // In-memory demo store until TenantDb migrations are introduced.
    private static readonly List<Invoice> Store = new();

    public InvoicesController(IWorkflowEngine workflow, IAuditService audit, ITenantContext tenant)
    {
        _workflow = workflow;
        _audit = audit;
        _tenant = tenant;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Invoice>> List()
    {
        var items = Store.Where(i => i.TenantId == _tenant.TenantId).ToList();
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<Invoice>> Create([FromBody] CreateInvoiceRequest request, CancellationToken ct)
    {
        var invoice = new Invoice
        {
            TenantId = _tenant.TenantId,
            CompanyId = _tenant.CompanyId,
            InvoiceNumber = request.InvoiceNumber,
            CustomerId = request.CustomerId,
            InvoiceDate = request.InvoiceDate,
            DueDate = request.DueDate,
            CurrencyCode = request.CurrencyCode,
            SubTotal = request.SubTotal,
            TaxAmount = request.TaxAmount,
            TotalAmount = request.SubTotal + request.TaxAmount,
            Status = "PendingApproval"
        };

        Store.Add(invoice);

        var wf = await _workflow.StartAsync("Finance", "Invoice", invoice.Id.ToString(), invoice.TotalAmount, ct);
        await _audit.WriteAsync(new AuditLog
        {
            Module = "Finance",
            Entity = "Invoice",
            EntityId = invoice.InvoiceNumber,
            Action = "Created",
            NewValue = invoice.Status
        }, ct);

        return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, new { invoice, workflow = wf });
    }

    [HttpGet("{id:guid}")]
    public ActionResult<Invoice> GetById(Guid id)
    {
        var invoice = Store.FirstOrDefault(i => i.Id == id && i.TenantId == _tenant.TenantId);
        return invoice is null ? NotFound() : Ok(invoice);
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<ActionResult> Approve(Guid id, [FromBody] ApproveRequest? request, CancellationToken ct)
    {
        var invoice = Store.FirstOrDefault(i => i.Id == id && i.TenantId == _tenant.TenantId);
        if (invoice is null) return NotFound();

        var old = invoice.Status;
        invoice.Status = "Approved";

        await _audit.WriteAsync(new AuditLog
        {
            Module = "Finance",
            Entity = "Invoice",
            EntityId = invoice.InvoiceNumber,
            Action = "Approved",
            OldValue = old,
            NewValue = invoice.Status
        }, ct);

        return Ok(invoice);
    }
}

public record CreateInvoiceRequest(
    string InvoiceNumber,
    Guid CustomerId,
    DateOnly InvoiceDate,
    DateOnly DueDate,
    string CurrencyCode,
    decimal SubTotal,
    decimal TaxAmount);

public record ApproveRequest(string? Comments);
