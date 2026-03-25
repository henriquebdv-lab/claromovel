using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.DTOs;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers;

/// <summary>
/// Endpoints CRUD de Cliente.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ClientesController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/clientes?includeRelated=true
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClienteDto>>> GetAll([FromQuery] bool includeRelated = false)
    {
        var query = _db.Clientes.AsNoTracking();

        if (includeRelated)
            query = query.Include(c => c.EstacoesCliente);

        var items = await query
            .Select(c => new ClienteDto
            {
                Id = c.Id,
                Nome = c.Nome,
                EstacoesCliente = includeRelated
                    ? c.EstacoesCliente.Select(e => new EstacaoClienteLookupDto
                    {
                        Id = e.Id,
                        Codigo = e.Codigo
                    }).ToList()
                    : null
            })
            .ToListAsync();

        return Ok(items);
    }

    // GET: api/clientes/{id}?includeRelated=true
    [HttpGet("{id:long}")]
    public async Task<ActionResult<ClienteDto>> GetById(long id, [FromQuery] bool includeRelated = false)
    {
        var query = _db.Clientes.AsNoTracking();

        if (includeRelated)
            query = query.Include(c => c.EstacoesCliente);

        var item = await query
            .Where(c => c.Id == id)
            .Select(c => new ClienteDto
            {
                Id = c.Id,
                Nome = c.Nome,
                EstacoesCliente = includeRelated
                    ? c.EstacoesCliente.Select(e => new EstacaoClienteLookupDto
                    {
                        Id = e.Id,
                        Codigo = e.Codigo
                    }).ToList()
                    : null
            })
            .FirstOrDefaultAsync();

        if (item is null)
            return NotFound();

        return Ok(item);
    }

    // POST: api/clientes
    [HttpPost]
    public async Task<ActionResult<ClienteDto>> Create(ClienteCreateDto dto)
    {
        var entity = new Cliente
        {
            Nome = dto.Nome
        };

        _db.Clientes.Add(entity);
        await _db.SaveChangesAsync();

        var result = new ClienteDto
        {
            Id = entity.Id,
            Nome = entity.Nome
        };

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, result);
    }

    // PUT: api/clientes/{id}
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, ClienteUpdateDto dto)
    {
        var entity = await _db.Clientes.FindAsync(id);
        if (entity is null)
            return NotFound();

        entity.Nome = dto.Nome;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/clientes/{id}
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await _db.Clientes.FindAsync(id);
        if (item is null)
            return NotFound();

        _db.Clientes.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
