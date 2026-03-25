using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.DTOs;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers;

/// <summary>
/// Endpoints CRUD de EstacaoEntrega.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class EstacoesEntregaController : ControllerBase
{
    private readonly AppDbContext _db;

    public EstacoesEntregaController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/estacoesentrega?includeRelated=true
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EstacaoEntregaDto>>> GetAll([FromQuery] bool includeRelated = false)
    {
        var query = _db.EstacoesEntrega.AsNoTracking();

        if (includeRelated)
            query = query.Include(e => e.Cidade);

        var items = await query
            .Select(e => new EstacaoEntregaDto
            {
                Id = e.Id,
                Nome = e.Nome,
                CidadeId = e.CidadeId,
                Cidade = includeRelated && e.Cidade != null
                    ? new CidadeLookupDto
                    {
                        Id = e.Cidade.Id,
                        Codigo = e.Cidade.Codigo,
                        Nome = e.Cidade.Nome
                    }
                    : null
            })
            .ToListAsync();

        return Ok(items);
    }

    // GET: api/estacoesentrega/{id}?includeRelated=true
    [HttpGet("{id:long}")]
    public async Task<ActionResult<EstacaoEntregaDto>> GetById(long id, [FromQuery] bool includeRelated = false)
    {
        var query = _db.EstacoesEntrega.AsNoTracking();

        if (includeRelated)
            query = query.Include(e => e.Cidade);

        var item = await query
            .Where(e => e.Id == id)
            .Select(e => new EstacaoEntregaDto
            {
                Id = e.Id,
                Nome = e.Nome,
                CidadeId = e.CidadeId,
                Cidade = includeRelated && e.Cidade != null
                    ? new CidadeLookupDto
                    {
                        Id = e.Cidade.Id,
                        Codigo = e.Cidade.Codigo,
                        Nome = e.Cidade.Nome
                    }
                    : null
            })
            .FirstOrDefaultAsync();

        if (item is null)
            return NotFound();

        return Ok(item);
    }

    // GET: api/estacoesentrega/{id}/clientes?includeRelated=true
    [HttpGet("{id:long}/clientes")]
    public async Task<ActionResult<IEnumerable<EstacaoClienteDto>>> GetClientesByEstacao(long id, [FromQuery] bool includeRelated = false)
    {
        var query = _db.Designacoes.AsNoTracking()
            .Where(d => d.InterfacePorta != null
                        && d.InterfacePorta.InstanciaAcesso != null
                        && d.InterfacePorta!.InstanciaAcesso!.EstacaoEntregaId == id);

        if (includeRelated)
            query = query
                .Include(d => d.EstacaoCliente!)
                .ThenInclude(ec => ec.Cliente);

        var clientesBase = query
            .Where(d => d.EstacaoCliente != null)
            .Select(d => d.EstacaoCliente!)
            .GroupBy(ec => ec.Id)
            .Select(g => g.First());

        var items = await clientesBase
            .Select(ec => new EstacaoClienteDto
            {
                Id = ec.Id,
                Codigo = ec.Codigo,
                ClienteId = ec.ClienteId,
                Cliente = includeRelated && ec.Cliente != null
                    ? new ClienteLookupDto
                    {
                        Id = ec.Cliente.Id,
                        Nome = ec.Cliente.Nome
                    }
                    : null
            })
            .ToListAsync();

        return Ok(items);
    }

    // GET: api/estacoesentrega/{id}/designacoes?includeRelated=true
    [HttpGet("{id:long}/designacoes")]
    public async Task<ActionResult<IEnumerable<DesignacaoDto>>> GetDesignacoesByEstacao(long id, [FromQuery] bool includeRelated = false)
    {
        var query = _db.Designacoes.AsNoTracking()
            .Where(d => d.InterfacePorta != null
                        && d.InterfacePorta.InstanciaAcesso != null
                        && d.InterfacePorta!.InstanciaAcesso!.EstacaoEntregaId == id);

        if (includeRelated)
            query = query
                .Include(d => d.InterfacePorta)
                .Include(d => d.Cliente)
                .Include(d => d.EstacaoCliente);

        var items = await query
            .Select(d => new DesignacaoDto
            {
                Id = d.Id,
                Data = d.Data,
                Vel = d.Vel,
                Oswf = d.Oswf,
                Cir = d.Cir,
                DesignacaoTexto = d.DesignacaoTexto,
                InterfacePortaId = d.InterfacePortaId,
                ClienteId = d.ClienteId,
                EstacaoClienteId = d.EstacaoClienteId,
                InterfacePorta = includeRelated && d.InterfacePorta != null
                    ? new InterfacePortaLookupDto
                    {
                        Id = d.InterfacePorta.Id,
                        Porta = d.InterfacePorta.Porta,
                        Posicao = d.InterfacePorta.Posicao
                    }
                    : null,
                Cliente = includeRelated && d.Cliente != null
                    ? new ClienteLookupDto
                    {
                        Id = d.Cliente.Id,
                        Nome = d.Cliente.Nome
                    }
                    : null,
                EstacaoCliente = includeRelated && d.EstacaoCliente != null
                    ? new EstacaoClienteLookupDto
                    {
                        Id = d.EstacaoCliente.Id,
                        Codigo = d.EstacaoCliente.Codigo
                    }
                    : null
            })
            .ToListAsync();

        return Ok(items);
    }

    // POST: api/estacoesentrega
    [HttpPost]
    public async Task<ActionResult<EstacaoEntregaDto>> Create(EstacaoEntregaCreateDto dto)
    {
        var entity = new EstacaoEntrega
        {
            Nome = dto.Nome,
            CidadeId = dto.CidadeId
        };

        _db.EstacoesEntrega.Add(entity);
        await _db.SaveChangesAsync();

        await EnsureInstanciaPadrao(entity.Id);

        var result = new EstacaoEntregaDto
        {
            Id = entity.Id,
            Nome = entity.Nome,
            CidadeId = entity.CidadeId
        };

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, result);
    }

    // PUT: api/estacoesentrega/{id}
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, EstacaoEntregaUpdateDto dto)
    {
        var entity = await _db.EstacoesEntrega.FindAsync(id);
        if (entity is null)
            return NotFound();

        entity.Nome = dto.Nome;
        entity.CidadeId = dto.CidadeId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/estacoesentrega/{id}
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await _db.EstacoesEntrega.FindAsync(id);
        if (item is null)
            return NotFound();

        _db.EstacoesEntrega.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task EnsureInstanciaPadrao(long estacaoEntregaId)
    {
        var existe = await _db.InstanciasAcesso
            .AnyAsync(i => i.EstacaoEntregaId == estacaoEntregaId && i.NumeroInstancia == 1);
        if (!existe)
        {
            _db.InstanciasAcesso.Add(new InstanciaAcesso
            {
                EstacaoEntregaId = estacaoEntregaId,
                NumeroInstancia = 1,
                Caminho = string.Empty,
                Banda = 0
            });
            await _db.SaveChangesAsync();
        }
    }
}
