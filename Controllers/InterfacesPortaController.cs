using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.DTOs;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers;

/// <summary>
/// Endpoints CRUD de InterfacePorta.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class InterfacesPortaController : ControllerBase
{
    private readonly AppDbContext _db;

    public InterfacesPortaController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/interfacesporta?includeRelated=true
    [HttpGet]
    public async Task<ActionResult<IEnumerable<InterfacePortaDto>>> GetAll([FromQuery] bool includeRelated = false)
    {
        var query = _db.InterfacesPorta.AsNoTracking();

        if (includeRelated)
            query = query.Include(i => i.InstanciaAcesso);

        var items = await query
            .Select(i => new InterfacePortaDto
            {
                Id = i.Id,
                Porta = i.Porta,
                Posicao = i.Posicao,
                PosZte = i.PosZte,
                Ip = i.Ip,
                InstanciaAcessoId = i.InstanciaAcessoId,
                InstanciaAcesso = includeRelated && i.InstanciaAcesso != null
                    ? new InstanciaAcessoLookupDto
                    {
                        Id = i.InstanciaAcesso.Id,
                        NumeroInstancia = i.InstanciaAcesso.NumeroInstancia,
                        Caminho = i.InstanciaAcesso.Caminho
                    }
                    : null
            })
            .ToListAsync();

        return Ok(items);
    }

    // GET: api/interfacesporta/{id}?includeRelated=true
    [HttpGet("{id:long}")]
    public async Task<ActionResult<InterfacePortaDto>> GetById(long id, [FromQuery] bool includeRelated = false)
    {
        var query = _db.InterfacesPorta.AsNoTracking();

        if (includeRelated)
            query = query.Include(i => i.InstanciaAcesso);

        var item = await query
            .Where(i => i.Id == id)
            .Select(i => new InterfacePortaDto
            {
                Id = i.Id,
                Porta = i.Porta,
                Posicao = i.Posicao,
                PosZte = i.PosZte,
                Ip = i.Ip,
                InstanciaAcessoId = i.InstanciaAcessoId,
                InstanciaAcesso = includeRelated && i.InstanciaAcesso != null
                    ? new InstanciaAcessoLookupDto
                    {
                        Id = i.InstanciaAcesso.Id,
                        NumeroInstancia = i.InstanciaAcesso.NumeroInstancia,
                        Caminho = i.InstanciaAcesso.Caminho
                    }
                    : null
            })
            .FirstOrDefaultAsync();

        if (item is null)
            return NotFound();

        return Ok(item);
    }

    // POST: api/interfacesporta
    [HttpPost]
    public async Task<ActionResult<InterfacePortaDto>> Create(InterfacePortaCreateDto dto)
    {
        var instancia = await _db.InstanciasAcesso
            .FirstOrDefaultAsync(i => i.Id == dto.InstanciaAcessoId);
        if (instancia is null)
            return BadRequest("Instancia de acesso nao encontrada.");

        var posicao = await ObterProximaPosicaoAsync(instancia.EstacaoEntregaId);

        var entity = new InterfacePorta
        {
            Porta = dto.Porta.Trim(),
            Posicao = posicao.ToString(),
            PosZte = string.IsNullOrWhiteSpace(dto.PosZte) ? null : dto.PosZte.Trim(),
            Ip = dto.Ip.Trim(),
            InstanciaAcessoId = dto.InstanciaAcessoId
        };

        _db.InterfacesPorta.Add(entity);
        await _db.SaveChangesAsync();

        var result = new InterfacePortaDto
        {
            Id = entity.Id,
            Porta = entity.Porta,
            Posicao = entity.Posicao,
            PosZte = entity.PosZte,
            Ip = entity.Ip,
            InstanciaAcessoId = entity.InstanciaAcessoId
        };

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, result);
    }

    // PUT: api/interfacesporta/{id}
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, InterfacePortaUpdateDto dto)
    {
        var entity = await _db.InterfacesPorta.FindAsync(id);
        if (entity is null)
            return NotFound();

        entity.Porta = dto.Porta;
        if (!string.IsNullOrWhiteSpace(dto.Posicao))
            entity.Posicao = dto.Posicao;
        entity.PosZte = string.IsNullOrWhiteSpace(dto.PosZte) ? null : dto.PosZte;
        entity.Ip = dto.Ip;
        entity.InstanciaAcessoId = dto.InstanciaAcessoId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/interfacesporta/{id}
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await _db.InterfacesPorta.FindAsync(id);
        if (item is null)
            return NotFound();

        _db.InterfacesPorta.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<int> ObterProximaPosicaoAsync(long estacaoEntregaId)
    {
        var posicoes = await _db.InterfacesPorta
            .Include(i => i.InstanciaAcesso)
            .Where(i => i.InstanciaAcesso != null && i.InstanciaAcesso.EstacaoEntregaId == estacaoEntregaId)
            .Select(i => i.Posicao)
            .ToListAsync();

        var usadas = new HashSet<int>();
        foreach (var pos in posicoes)
        {
            if (int.TryParse(pos, out var valor) && valor > 0)
                usadas.Add(valor);
        }

        var proxima = 1;
        while (usadas.Contains(proxima))
            proxima++;

        return proxima;
    }

}

