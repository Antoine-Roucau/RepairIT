using System.Text;
using Microsoft.AspNetCore.Mvc;
using RepairIT.CustomerService.Services;
using RepairIT.Shared;

namespace RepairIT.CustomerService.Controllers;

// requetes HTTP pour les clients
[ApiController]
[Route("api/clients")]
public class ClientsController(IClientService clientService) : ControllerBase
{
    // GET /api/clients
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await clientService.GetAllAsync(cancellationToken));
    }

    // GET /api/clients/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var client = await clientService.GetByIdAsync(id, cancellationToken);
        return client is null ? NotFound() : Ok(client);
    }

    // POST /api/clients
    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create(ClientRequest request, CancellationToken cancellationToken)
    {
        var cree = await clientService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = cree.Id }, cree);
    }

    // PUT /api/clients/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ClientRequest request, CancellationToken cancellationToken)
    {
        return await clientService.UpdateAsync(id, request, cancellationToken) ? NoContent() : NotFound();
    }

    // GET /api/clients/export (telecharge clients.csv)
    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var csv = await clientService.ExportCsvAsync(cancellationToken);

        // BOM UTF-8 pour qu'Excel affiche bien les accents
        var contenu = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray();
        return File(contenu, "text/csv", "clients.csv");
    }
}