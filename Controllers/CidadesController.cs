using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.DTOs;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers;

/// <summary>
/// Endpoints CRUD de Cidade.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CidadesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CidadesController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/cidades?includeRelated=true
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CidadeDto>>> GetAll([FromQuery] bool includeRelated = false)
    {
        var query = _db.Cidades.AsNoTracking();

        if (includeRelated)
            query = query.Include(c => c.EstacoesEntrega);

        var items = await query
            .Select(c => new CidadeDto
            {
                Id = c.Id,
                Codigo = c.Codigo,
                Nome = c.Nome,
                EstacoesEntrega = includeRelated
                    ? c.EstacoesEntrega.Select(e => new EstacaoEntregaLookupDto
                    {
                        Id = e.Id,
                        Nome = e.Nome
                    }).ToList()
                    : null
            })
            .ToListAsync();

        return Ok(items);
    }

    // GET: api/cidades/{id}?includeRelated=true
    [HttpGet("{id:long}")]
    public async Task<ActionResult<CidadeDto>> GetById(long id, [FromQuery] bool includeRelated = false)
    {
        var query = _db.Cidades.AsNoTracking();

        if (includeRelated)
            query = query.Include(c => c.EstacoesEntrega);

        var item = await query
            .Where(c => c.Id == id)
            .Select(c => new CidadeDto
            {
                Id = c.Id,
                Codigo = c.Codigo,
                Nome = c.Nome,
                EstacoesEntrega = includeRelated
                    ? c.EstacoesEntrega.Select(e => new EstacaoEntregaLookupDto
                    {
                        Id = e.Id,
                        Nome = e.Nome
                    }).ToList()
                    : null
            })
            .FirstOrDefaultAsync();

        if (item is null)
            return NotFound();

        return Ok(item);
    }

    // POST: api/cidades
    [HttpPost]
    public async Task<ActionResult<CidadeDto>> Create(CidadeCreateDto dto)
    {
        var entity = new Cidade
        {
            Codigo = dto.Codigo,
            Nome = dto.Nome
        };

        _db.Cidades.Add(entity);
        await _db.SaveChangesAsync();

        var result = new CidadeDto
        {
            Id = entity.Id,
            Codigo = entity.Codigo,
            Nome = entity.Nome
        };

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, result);
    }

    // PUT: api/cidades/{id}
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, CidadeUpdateDto dto)
    {
        var entity = await _db.Cidades.FindAsync(id);
        if (entity is null)
            return NotFound();

        entity.Codigo = dto.Codigo;
        entity.Nome = dto.Nome;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/cidades/{id}
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await _db.Cidades.FindAsync(id);
        if (item is null)
            return NotFound();

        _db.Cidades.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
