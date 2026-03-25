using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.DTOs;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers;

/// <summary>
/// Endpoints CRUD de InstanciaAcesso.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class InstanciasAcessoController : ControllerBase
{
    private readonly AppDbContext _db;

    public InstanciasAcessoController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/instanciasacesso?includeRelated=true
    [HttpGet]
    public async Task<ActionResult<IEnumerable<InstanciaAcessoDto>>> GetAll([FromQuery] bool includeRelated = false)
    {
        var query = _db.InstanciasAcesso.AsNoTracking();

        if (includeRelated)
            query = query.Include(i => i.EstacaoEntrega);

        var items = await query
            .Select(i => new InstanciaAcessoDto
            {
                Id = i.Id,
                NumeroInstancia = i.NumeroInstancia,
                Caminho = i.Caminho,
                Banda = i.Banda,
                EstacaoEntregaId = i.EstacaoEntregaId,
                EstacaoEntrega = includeRelated && i.EstacaoEntrega != null
                    ? new EstacaoEntregaLookupDto
                    {
                        Id = i.EstacaoEntrega.Id,
                        Nome = i.EstacaoEntrega.Nome
                    }
                    : null
            })
            .ToListAsync();

        return Ok(items);
    }

    // GET: api/instanciasacesso/{id}?includeRelated=true
    [HttpGet("{id:long}")]
    public async Task<ActionResult<InstanciaAcessoDto>> GetById(long id, [FromQuery] bool includeRelated = false)
    {
        var query = _db.InstanciasAcesso.AsNoTracking();

        if (includeRelated)
            query = query.Include(i => i.EstacaoEntrega);

        var item = await query
            .Where(i => i.Id == id)
            .Select(i => new InstanciaAcessoDto
            {
                Id = i.Id,
                NumeroInstancia = i.NumeroInstancia,
                Caminho = i.Caminho,
                Banda = i.Banda,
                EstacaoEntregaId = i.EstacaoEntregaId,
                EstacaoEntrega = includeRelated && i.EstacaoEntrega != null
                    ? new EstacaoEntregaLookupDto
                    {
                        Id = i.EstacaoEntrega.Id,
                        Nome = i.EstacaoEntrega.Nome
                    }
                    : null
            })
            .FirstOrDefaultAsync();

        if (item is null)
            return NotFound();

        return Ok(item);
    }

    // POST: api/instanciasacesso
    [HttpPost]
    public async Task<ActionResult<InstanciaAcessoDto>> Create(InstanciaAcessoCreateDto dto)
    {
        var entity = new InstanciaAcesso
        {
            NumeroInstancia = dto.NumeroInstancia,
            Caminho = dto.Caminho,
            Banda = dto.Banda,
            EstacaoEntregaId = dto.EstacaoEntregaId
        };

        _db.InstanciasAcesso.Add(entity);
        await _db.SaveChangesAsync();

        var result = new InstanciaAcessoDto
        {
            Id = entity.Id,
            NumeroInstancia = entity.NumeroInstancia,
            Caminho = entity.Caminho,
            Banda = entity.Banda,
            EstacaoEntregaId = entity.EstacaoEntregaId
        };

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, result);
    }

    // PUT: api/instanciasacesso/{id}
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, InstanciaAcessoUpdateDto dto)
    {
        var entity = await _db.InstanciasAcesso.FindAsync(id);
        if (entity is null)
            return NotFound();

        entity.NumeroInstancia = dto.NumeroInstancia;
        entity.Caminho = dto.Caminho;
        entity.Banda = dto.Banda;
        entity.EstacaoEntregaId = dto.EstacaoEntregaId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/instanciasacesso/{id}
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await _db.InstanciasAcesso.FindAsync(id);
        if (item is null)
            return NotFound();

        _db.InstanciasAcesso.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
