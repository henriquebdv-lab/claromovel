using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.DTOs;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers;

/// <summary>
/// Endpoints CRUD de EstacaoCliente.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class EstacoesClienteController : ControllerBase
{
    private readonly AppDbContext _db;

    public EstacoesClienteController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/estacoescliente?includeRelated=true
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EstacaoClienteDto>>> GetAll([FromQuery] bool includeRelated = false)
    {
        var query = _db.EstacoesCliente.AsNoTracking();

        if (includeRelated)
            query = query.Include(e => e.Cliente);

        var items = await query
            .Select(e => new EstacaoClienteDto
            {
                Id = e.Id,
                Codigo = e.Codigo,
                ClienteId = e.ClienteId,
                Cliente = includeRelated && e.Cliente != null
                    ? new ClienteLookupDto
                    {
                        Id = e.Cliente.Id,
                        Nome = e.Cliente.Nome
                    }
                    : null
            })
            .ToListAsync();

        return Ok(items);
    }

    // GET: api/estacoescliente/{id}?includeRelated=true
    [HttpGet("{id:long}")]
    public async Task<ActionResult<EstacaoClienteDto>> GetById(long id, [FromQuery] bool includeRelated = false)
    {
        var query = _db.EstacoesCliente.AsNoTracking();

        if (includeRelated)
            query = query.Include(e => e.Cliente);

        var item = await query
            .Where(e => e.Id == id)
            .Select(e => new EstacaoClienteDto
            {
                Id = e.Id,
                Codigo = e.Codigo,
                ClienteId = e.ClienteId,
                Cliente = includeRelated && e.Cliente != null
                    ? new ClienteLookupDto
                    {
                        Id = e.Cliente.Id,
                        Nome = e.Cliente.Nome
                    }
                    : null
            })
            .FirstOrDefaultAsync();

        if (item is null)
            return NotFound();

        return Ok(item);
    }

    // POST: api/estacoescliente
    [HttpPost]
    public async Task<ActionResult<EstacaoClienteDto>> Create(EstacaoClienteCreateDto dto)
    {
        var entity = new EstacaoCliente
        {
            Codigo = dto.Codigo,
            ClienteId = dto.ClienteId
        };

        _db.EstacoesCliente.Add(entity);
        await _db.SaveChangesAsync();

        var result = new EstacaoClienteDto
        {
            Id = entity.Id,
            Codigo = entity.Codigo,
            ClienteId = entity.ClienteId
        };

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, result);
    }

    // PUT: api/estacoescliente/{id}
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, EstacaoClienteUpdateDto dto)
    {
        var entity = await _db.EstacoesCliente.FindAsync(id);
        if (entity is null)
            return NotFound();

        entity.Codigo = dto.Codigo;
        entity.ClienteId = dto.ClienteId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/estacoescliente/{id}
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await _db.EstacoesCliente.FindAsync(id);
        if (item is null)
            return NotFound();

        _db.EstacoesCliente.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
