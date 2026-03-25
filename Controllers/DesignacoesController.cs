using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.DTOs;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers;

/// <summary>
/// Endpoints CRUD de Designacao.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DesignacoesController : ControllerBase
{
    private readonly AppDbContext _db;

    public DesignacoesController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/designacoes?includeRelated=true
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DesignacaoDto>>> GetAll([FromQuery] bool includeRelated = false)
    {
        var query = _db.Designacoes.AsNoTracking();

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

    // GET: api/designacoes/{id}?includeRelated=true
    [HttpGet("{id:long}")]
    public async Task<ActionResult<DesignacaoDto>> GetById(long id, [FromQuery] bool includeRelated = false)
    {
        var query = _db.Designacoes.AsNoTracking();

        if (includeRelated)
            query = query
                .Include(d => d.InterfacePorta)
                .Include(d => d.Cliente)
                .Include(d => d.EstacaoCliente);

        var item = await query
            .Where(d => d.Id == id)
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
            .FirstOrDefaultAsync();

        if (item is null)
            return NotFound();

        return Ok(item);
    }

    // POST: api/designacoes
    [HttpPost]
    public async Task<ActionResult<DesignacaoDto>> Create(DesignacaoCreateDto dto)
    {
        var entity = new Designacao
        {
            Data = dto.Data,
            Vel = dto.Vel,
            Oswf = string.IsNullOrWhiteSpace(dto.Oswf) ? null : dto.Oswf.Trim(),
            Cir = string.IsNullOrWhiteSpace(dto.Cir) ? null : dto.Cir.Trim(),
            DesignacaoTexto = string.IsNullOrWhiteSpace(dto.DesignacaoTexto) ? null : dto.DesignacaoTexto.Trim(),
            InterfacePortaId = dto.InterfacePortaId,
            ClienteId = dto.ClienteId,
            EstacaoClienteId = dto.EstacaoClienteId
        };

        _db.Designacoes.Add(entity);
        await _db.SaveChangesAsync();

        var result = new DesignacaoDto
        {
            Id = entity.Id,
            Data = entity.Data,
            Vel = entity.Vel,
            Oswf = entity.Oswf,
            Cir = entity.Cir,
            DesignacaoTexto = entity.DesignacaoTexto,
            InterfacePortaId = entity.InterfacePortaId,
            ClienteId = entity.ClienteId,
            EstacaoClienteId = entity.EstacaoClienteId
        };

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, result);
    }

    
    // PUT: api/designacoes/{id}
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, DesignacaoUpdateDto dto)
    {
        var entity = await _db.Designacoes.FindAsync(id);
        if (entity is null)
            return NotFound();

        entity.Data = dto.Data;
        entity.Vel = dto.Vel;
        entity.Oswf = string.IsNullOrWhiteSpace(dto.Oswf) ? null : dto.Oswf.Trim();
        entity.Cir = string.IsNullOrWhiteSpace(dto.Cir) ? null : dto.Cir.Trim();
        entity.DesignacaoTexto = string.IsNullOrWhiteSpace(dto.DesignacaoTexto) ? null : dto.DesignacaoTexto.Trim();

        if (dto.InterfacePortaId.HasValue)
        {
            var interfaceExiste = await _db.InterfacesPorta.AnyAsync(i => i.Id == dto.InterfacePortaId.Value);
            if (!interfaceExiste)
                return BadRequest("Interface informada nao existe.");
            entity.InterfacePortaId = dto.InterfacePortaId.Value;
        }

        long? clienteId = null;
        if (dto.ClienteId.HasValue)
        {
            var clienteExiste = await _db.Clientes.AnyAsync(c => c.Id == dto.ClienteId.Value);
            if (!clienteExiste)
                return BadRequest("Cliente informado nao existe.");
            clienteId = dto.ClienteId.Value;
        }
        else if (!string.IsNullOrWhiteSpace(dto.ClienteNome))
        {
            var nome = dto.ClienteNome.Trim();
            var cliente = await _db.Clientes.FirstOrDefaultAsync(c => c.Nome == nome);
            if (cliente is null)
            {
                cliente = new Cliente { Nome = nome };
                _db.Clientes.Add(cliente);
                await _db.SaveChangesAsync();
            }
            clienteId = cliente.Id;
        }

        long? estacaoClienteId = null;
        if (dto.EstacaoClienteId.HasValue)
        {
            var estacaoClienteExiste = await _db.EstacoesCliente.AnyAsync(e => e.Id == dto.EstacaoClienteId.Value);
            if (!estacaoClienteExiste)
                return BadRequest("Estacao do cliente informada nao existe.");
            estacaoClienteId = dto.EstacaoClienteId.Value;
        }
        else if (!string.IsNullOrWhiteSpace(dto.EstacaoClienteCodigo))
        {
            if (!clienteId.HasValue)
                return BadRequest("Informe cliente para estacao.");

            var codigo = dto.EstacaoClienteCodigo.Trim();
            var existente = await _db.EstacoesCliente
                .FirstOrDefaultAsync(e => e.Codigo == codigo && e.ClienteId == clienteId.Value);
            if (existente is not null)
            {
                estacaoClienteId = existente.Id;
            }
            else
            {
                var novaEstacao = new EstacaoCliente
                {
                    Codigo = codigo,
                    ClienteId = clienteId.Value
                };
                _db.EstacoesCliente.Add(novaEstacao);
                await _db.SaveChangesAsync();
                estacaoClienteId = novaEstacao.Id;
            }
        }

        entity.ClienteId = clienteId;
        entity.EstacaoClienteId = estacaoClienteId;

        await _db.SaveChangesAsync();
        return NoContent();
    }


    // DELETE: api/designacoes/{id}
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await _db.Designacoes
            .Include(d => d.InterfacePorta)
                .ThenInclude(i => i.InstanciaAcesso)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (item is null)
            return NotFound();

        var interfaceId = item.InterfacePortaId;
        var estacaoEntregaId = item.InterfacePorta?.InstanciaAcesso?.EstacaoEntregaId;

        _db.Designacoes.Remove(item);
        await _db.SaveChangesAsync();

        var removeInterface = false;
        if (interfaceId > 0)
        {
            var hasOther = await _db.Designacoes.AnyAsync(d => d.InterfacePortaId == interfaceId);
            if (!hasOther)
            {
                var iface = await _db.InterfacesPorta.FindAsync(interfaceId);
                if (iface is not null)
                {
                    _db.InterfacesPorta.Remove(iface);
                    await _db.SaveChangesAsync();
                    removeInterface = true;
                }
            }
        }

        if (removeInterface && estacaoEntregaId.HasValue)
        {
            await ReorganizarPosicoesAsync(estacaoEntregaId.Value);
        }

        return NoContent();
    }

    private async Task ReorganizarPosicoesAsync(long estacaoEntregaId)
    {
        var interfaces = await _db.InterfacesPorta
            .Include(i => i.InstanciaAcesso)
            .Where(i => i.InstanciaAcesso != null && i.InstanciaAcesso.EstacaoEntregaId == estacaoEntregaId)
            .ToListAsync();

        var ordenadas = interfaces
            .Select(i => new
            {
                Interface = i,
                Posicao = int.TryParse(i.Posicao, out var valor) ? valor : int.MaxValue
            })
            .OrderBy(i => i.Posicao)
            .ThenBy(i => i.Interface.Id)
            .ToList();

        var seq = 1;
        foreach (var item in ordenadas)
        {
            item.Interface.Posicao = seq.ToString();
            seq++;
        }

        await _db.SaveChangesAsync();
    }
}
