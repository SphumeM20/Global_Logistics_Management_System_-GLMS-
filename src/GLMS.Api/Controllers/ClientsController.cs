using GLMS.Api.Data;
using GLMS.Domain.Dtos;
using GLMS.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly GlmsDbContext _db;

    public ClientsController(GlmsDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients()
    {
        var clients = await _db.Clients
            .OrderBy(c => c.Name)
            .Select(c => new ClientDto(c.Id, c.Name, c.ContactDetails, c.Region))
            .ToListAsync();

        return Ok(clients);
    }

    [HttpPost]
    public async Task<ActionResult<ClientDto>> CreateClient(CreateClientRequest request)
    {
        var client = new Client
        {
            Name = request.Name,
            ContactDetails = request.ContactDetails,
            Region = request.Region
        };

        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        var dto = new ClientDto(client.Id, client.Name, client.ContactDetails, client.Region);
        return CreatedAtAction(nameof(GetClients), new { id = client.Id }, dto);
    }
}
