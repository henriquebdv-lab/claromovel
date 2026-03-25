using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.DTOs;
using EstacaoMovelClaro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EstacaoMovelClaro.Controllers;

[ApiController]
[Route("api/planilha")]
public class PlanilhaController : ControllerBase
{
    private readonly AppDbContext _db;

    public PlanilhaController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("resumo")]
    public async Task<ActionResult<IEnumerable<PlanilhaResumoCidadeDto>>> GetResumo()
    {
        var cidades = await _db.Cidades
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .Select(c => new PlanilhaResumoCidadeDto
            {
                Id = c.Id,
                Codigo = c.Codigo,
                Nome = c.Nome,
                EstacoesEntrega = c.EstacoesEntrega
                    .OrderBy(e => e.Nome)
                    .Select(e => new PlanilhaResumoEstacaoDto
                    {
                        Id = e.Id,
                        Nome = e.Nome,
                        BandaTotal = e.InstanciasAcesso.Sum(i => i.Banda),
                        TotalEmUso = e.InstanciasAcesso
                            .SelectMany(i => i.InterfacesPorta)
                            .SelectMany(p => p.Designacoes)
                            .Sum(d => d.Vel ?? 0m)
                    })
                    .ToList()
            })
            .ToListAsync();

        return Ok(cidades);
    }

    [HttpGet("estacao-entrega/{id:long}")]
    public async Task<ActionResult<PlanilhaEstacaoEntregaDto>> GetPlanilha(long id)
    {
        var estacao = await _db.EstacoesEntrega
            .AsNoTracking()
            .Include(e => e.Cidade)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (estacao is null)
            return NotFound();

        // Garante que a instancia 1 exista automaticamente ao abrir a planilha
        var instanciaPadrao = await _db.InstanciasAcesso
            .FirstOrDefaultAsync(i => i.EstacaoEntregaId == id && i.NumeroInstancia == 1);
        if (instanciaPadrao is null)
        {
            instanciaPadrao = new InstanciaAcesso
            {
                EstacaoEntregaId = id,
                NumeroInstancia = 1,
                Caminho = string.Empty,
                Banda = 0
            };
            _db.InstanciasAcesso.Add(instanciaPadrao);
            await _db.SaveChangesAsync();
        }

        var instancias = await _db.InstanciasAcesso
            .AsNoTracking()
            .Where(i => i.EstacaoEntregaId == id)
            .OrderBy(i => i.NumeroInstancia)
            .Select(i => new PlanilhaInstanciaAcessoLookupDto
            {
                Id = i.Id,
                NumeroInstancia = i.NumeroInstancia
            })
            .ToListAsync();

        var interfaces = await _db.InterfacesPorta
            .AsNoTracking()
            .Include(i => i.InstanciaAcesso)
            .Where(i => i.InstanciaAcesso != null && i.InstanciaAcesso.EstacaoEntregaId == id)
            .OrderBy(i => i.Porta)
            .Select(i => new PlanilhaInterfacePortaLookupDto
            {
                Id = i.Id,
                InstanciaAcessoId = i.InstanciaAcessoId,
                Porta = i.Porta,
                Posicao = i.Posicao,
                PosZte = i.PosZte,
                Ip = i.Ip
            })
            .ToListAsync();

        var linhas = await _db.Designacoes
            .AsNoTracking()
            .Include(d => d.InterfacePorta)
                .ThenInclude(i => i.InstanciaAcesso)
            .Include(d => d.Cliente)
            .Include(d => d.EstacaoCliente)
            .Where(d => d.InterfacePorta != null
                && d.InterfacePorta.InstanciaAcesso != null
                && d.InterfacePorta.InstanciaAcesso.EstacaoEntregaId == id)
            .OrderBy(d => d.InterfacePorta!.Porta)
            .Select(d => new PlanilhaLinhaDto
            {
                DesignacaoId = d.Id,
                InterfacePortaId = d.InterfacePortaId,
                InstanciaAcessoId = d.InterfacePorta!.InstanciaAcessoId,
                NumeroInstancia = d.InterfacePorta.InstanciaAcesso!.NumeroInstancia,
                Porta = d.InterfacePorta.Porta,
                Posicao = d.InterfacePorta.Posicao,
                PosZte = d.InterfacePorta.PosZte,
                Ip = d.InterfacePorta.Ip,
                ClienteId = d.ClienteId,
                ClienteNome = d.Cliente != null ? d.Cliente.Nome : string.Empty,
                EstacaoClienteId = d.EstacaoClienteId,
                EstacaoClienteCodigo = d.EstacaoCliente != null ? d.EstacaoCliente.Codigo : string.Empty,
                Data = d.Data,
                Vel = d.Vel,
                Oswf = d.Oswf,
                Cir = d.Cir,
                DesignacaoTexto = d.DesignacaoTexto
            })
            .ToListAsync();

        var clientes = await _db.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .Select(c => new ClienteLookupDto
            {
                Id = c.Id,
                Nome = c.Nome
            })
            .ToListAsync();

        var estacoesCliente = await _db.EstacoesCliente
            .AsNoTracking()
            .OrderBy(e => e.Codigo)
            .Select(e => new PlanilhaEstacaoClienteLookupDto
            {
                Id = e.Id,
                ClienteId = e.ClienteId,
                Codigo = e.Codigo
            })
            .ToListAsync();

        var bandaTotal = await _db.InstanciasAcesso
            .AsNoTracking()
            .Where(i => i.EstacaoEntregaId == id)
            .SumAsync(i => (decimal?)i.Banda) ?? 0m;

        var bandaInstancia1 = await _db.InstanciasAcesso
            .AsNoTracking()
            .Where(i => i.EstacaoEntregaId == id && i.NumeroInstancia == 1)
            .Select(i => (decimal?)i.Banda)
            .FirstOrDefaultAsync();

        var result = new PlanilhaEstacaoEntregaDto
        {
            EstacaoEntregaId = estacao.Id,
            EstacaoEntregaNome = estacao.Nome,
            BandaTotal = bandaTotal,
            BandaInstancia1 = bandaInstancia1,
            CidadeId = estacao.CidadeId,
            CidadeNome = estacao.Cidade?.Nome ?? string.Empty,
            Linhas = linhas,
            Lookups = new PlanilhaLookupsDto
            {
                Clientes = clientes,
                EstacoesCliente = estacoesCliente,
                InstanciasAcesso = instancias,
                InterfacesPorta = interfaces
            }
        };

        return Ok(result);
    }

    [HttpPut("estacao-entrega/{id:long}/banda")]
    public async Task<ActionResult<object>> UpdateBandaTotal(long id, PlanilhaBandaUpdateDto dto)
    {
        if (dto.Banda < 0)
            return BadRequest("Banda invalida.");

        var estacao = await _db.EstacoesEntrega.FindAsync(id);
        if (estacao is null)
            return NotFound();

        var instancia = await _db.InstanciasAcesso
            .FirstOrDefaultAsync(i => i.EstacaoEntregaId == id && i.NumeroInstancia == 1);

        if (instancia is null)
        {
            instancia = new InstanciaAcesso
            {
                EstacaoEntregaId = id,
                NumeroInstancia = 1,
                Caminho = string.Empty,
                Banda = 0
            };
            _db.InstanciasAcesso.Add(instancia);
            await _db.SaveChangesAsync();
        }

        instancia.Banda = dto.Banda;
        await _db.SaveChangesAsync();

        var bandaTotal = await _db.InstanciasAcesso
            .AsNoTracking()
            .Where(i => i.EstacaoEntregaId == id)
            .SumAsync(i => (decimal?)i.Banda) ?? 0m;

        return Ok(new
        {
            bandaTotal,
            bandaInstancia1 = instancia.Banda
        });
    }
    [HttpPost("base")]
    public async Task<ActionResult<PlanilhaInterfacePortaLookupDto>> CreateBase(PlanilhaBaseCreateDto dto)
    {
        if (dto.EstacaoEntregaId <= 0)
            return BadRequest("EstacaoEntregaId invalido.");

        if (string.IsNullOrWhiteSpace(dto.Porta))
            return BadRequest("PORTA e obrigatoria.");

        if (string.IsNullOrWhiteSpace(dto.Ip))
            return BadRequest("IP e obrigatorio.");

        var estacao = await _db.EstacoesEntrega
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == dto.EstacaoEntregaId);

        if (estacao is null)
            return BadRequest("EstacaoEntrega nao encontrada.");

        var instancia = await EnsureInstanciaPadraoAsync(dto.EstacaoEntregaId);
        var posicao = await ObterProximaPosicaoAsync(dto.EstacaoEntregaId);

        var novaInterface = new InterfacePorta
        {
            Porta = dto.Porta.Trim(),
            Posicao = posicao.ToString(),
            PosZte = string.IsNullOrWhiteSpace(dto.PosZte) ? null : dto.PosZte.Trim(),
            Ip = dto.Ip.Trim(),
            InstanciaAcessoId = instancia.Id
        };

        _db.InterfacesPorta.Add(novaInterface);
        await _db.SaveChangesAsync();

        var result = new PlanilhaInterfacePortaLookupDto
        {
            Id = novaInterface.Id,
            InstanciaAcessoId = instancia.Id,
            Porta = novaInterface.Porta,
            Posicao = novaInterface.Posicao,
            PosZte = novaInterface.PosZte,
            Ip = novaInterface.Ip
        };

        return Ok(result);
    }
    [HttpPost("linha")]
    public async Task<ActionResult<PlanilhaLinhaDto>> CreateLinha(PlanilhaLinhaCreateDto dto)
    {
        if (dto.EstacaoEntregaId <= 0)
            return BadRequest("EstacaoEntregaId invalido.");

        var estacao = await _db.EstacoesEntrega
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == dto.EstacaoEntregaId);

        if (estacao is null)
            return BadRequest("EstacaoEntrega nao encontrada.");

        await using var tx = await _db.Database.BeginTransactionAsync();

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
            var novoCliente = new Cliente { Nome = dto.ClienteNome.Trim() };
            _db.Clientes.Add(novoCliente);
            await _db.SaveChangesAsync();
            clienteId = novoCliente.Id;
        }

        long? estacaoClienteId = null;
        if (dto.EstacaoClienteId.HasValue)
        {
            var estacaoClienteExiste = await _db.EstacoesCliente.AnyAsync(e => e.Id == dto.EstacaoClienteId.Value);
            if (!estacaoClienteExiste)
                return BadRequest("Estacao do cliente informada nao existe.");
            estacaoClienteId = dto.EstacaoClienteId.Value;
        }
        else if (!string.IsNullOrWhiteSpace(dto.EstacaoClienteCodigo) && clienteId.HasValue)
        {
            var codigo = dto.EstacaoClienteCodigo.Trim();
            var existente = await _db.EstacoesCliente
                .FirstOrDefaultAsync(e => e.Codigo == codigo && e.ClienteId == clienteId.Value);
            if (existente is not null)
            {
                estacaoClienteId = existente.Id;
            }
            else
            {
                var novaEstacaoCliente = new EstacaoCliente
                {
                    Codigo = codigo,
                    ClienteId = clienteId.Value
                };
                _db.EstacoesCliente.Add(novaEstacaoCliente);
                await _db.SaveChangesAsync();
                estacaoClienteId = novaEstacaoCliente.Id;
            }
        }

        long interfacePortaId;
        long instanciaAcessoId;

        if (dto.InterfacePortaId.HasValue)
        {
            var interfaceExistente = await _db.InterfacesPorta
                .Include(i => i.InstanciaAcesso)
                .FirstOrDefaultAsync(i => i.Id == dto.InterfacePortaId.Value);

            if (interfaceExistente is null || interfaceExistente.InstanciaAcesso is null)
                return BadRequest("InterfacePorta informada nao existe.");

            if (interfaceExistente.InstanciaAcesso.EstacaoEntregaId != dto.EstacaoEntregaId)
                return BadRequest("InterfacePorta nao pertence a estacao informada.");

            interfacePortaId = interfaceExistente.Id;
            instanciaAcessoId = interfaceExistente.InstanciaAcessoId;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(dto.Porta))
                return BadRequest("Porta e obrigatoria.");

            if (string.IsNullOrWhiteSpace(dto.Ip))
                return BadRequest("IP e obrigatorio.");

            InstanciaAcesso instancia;

            if (dto.InstanciaAcessoId.HasValue)
            {
                instancia = await _db.InstanciasAcesso
                    .FirstOrDefaultAsync(i => i.Id == dto.InstanciaAcessoId.Value);
                if (instancia is null)
                    return BadRequest("Instancia de acesso nao encontrada.");
                if (instancia.EstacaoEntregaId != dto.EstacaoEntregaId)
                    return BadRequest("Instancia de acesso nao pertence a estacao informada.");
            }
            else
            {
                var numero = dto.NumeroInstancia ?? 1;
                var instanciaExistente = await _db.InstanciasAcesso
                    .FirstOrDefaultAsync(i => i.EstacaoEntregaId == dto.EstacaoEntregaId && i.NumeroInstancia == numero);
                if (instanciaExistente is not null)
                {
                    instancia = instanciaExistente;
                }
                else
                {
                    instancia = new InstanciaAcesso
                    {
                        EstacaoEntregaId = dto.EstacaoEntregaId,
                        NumeroInstancia = numero,
                        Caminho = string.Empty,
                        Banda = 0
                    };
                    _db.InstanciasAcesso.Add(instancia);
                    await _db.SaveChangesAsync();
                }
            }

            var posicao = await ObterProximaPosicaoAsync(dto.EstacaoEntregaId);

            var novaInterface = new InterfacePorta
            {
                Porta = dto.Porta!.Trim(),
                Posicao = posicao.ToString(),
                PosZte = string.IsNullOrWhiteSpace(dto.PosZte) ? null : dto.PosZte.Trim(),
                Ip = dto.Ip!.Trim(),
                InstanciaAcessoId = instancia.Id
            };

            _db.InterfacesPorta.Add(novaInterface);
            await _db.SaveChangesAsync();

            interfacePortaId = novaInterface.Id;
            instanciaAcessoId = instancia.Id;
        }

        var designacao = new Designacao
        {
            Data = dto.Data,
            Vel = dto.Vel,
            Oswf = string.IsNullOrWhiteSpace(dto.Oswf) ? null : dto.Oswf.Trim(),
            Cir = string.IsNullOrWhiteSpace(dto.Cir) ? null : dto.Cir.Trim(),
            DesignacaoTexto = string.IsNullOrWhiteSpace(dto.DesignacaoTexto) ? null : dto.DesignacaoTexto.Trim(),
            InterfacePortaId = interfacePortaId,
            ClienteId = clienteId,
            EstacaoClienteId = estacaoClienteId
        };

        _db.Designacoes.Add(designacao);
        await _db.SaveChangesAsync();

        await tx.CommitAsync();

        var interfaceInfo = await _db.InterfacesPorta
            .AsNoTracking()
            .Include(i => i.InstanciaAcesso)
            .FirstAsync(i => i.Id == interfacePortaId);

        string clienteNome = string.Empty;
        if (clienteId.HasValue)
        {
            var cliente = await _db.Clientes.AsNoTracking().FirstAsync(c => c.Id == clienteId.Value);
            clienteNome = cliente.Nome;
        }

        string estacaoCodigo = string.Empty;
        if (estacaoClienteId.HasValue)
        {
            var estacaoCliente = await _db.EstacoesCliente.AsNoTracking().FirstAsync(e => e.Id == estacaoClienteId.Value);
            estacaoCodigo = estacaoCliente.Codigo;
        }

        var result = new PlanilhaLinhaDto
        {
            DesignacaoId = designacao.Id,
            InterfacePortaId = interfacePortaId,
            InstanciaAcessoId = interfaceInfo.InstanciaAcessoId,
            NumeroInstancia = interfaceInfo.InstanciaAcesso?.NumeroInstancia ?? 0,
            Porta = interfaceInfo.Porta,
            Posicao = interfaceInfo.Posicao,
            PosZte = interfaceInfo.PosZte,
            Ip = interfaceInfo.Ip,
            ClienteId = clienteId,
            ClienteNome = clienteNome,
            EstacaoClienteId = estacaoClienteId,
            EstacaoClienteCodigo = estacaoCodigo,
            Data = designacao.Data,
            Vel = designacao.Vel,
            Oswf = designacao.Oswf,
            Cir = designacao.Cir,
            DesignacaoTexto = designacao.DesignacaoTexto
        };

        return Ok(result);
    }

    private async Task<InstanciaAcesso> EnsureInstanciaPadraoAsync(long estacaoEntregaId)
    {
        var instancia = await _db.InstanciasAcesso
            .FirstOrDefaultAsync(i => i.EstacaoEntregaId == estacaoEntregaId && i.NumeroInstancia == 1);
        if (instancia is null)
        {
            instancia = new InstanciaAcesso
            {
                EstacaoEntregaId = estacaoEntregaId,
                NumeroInstancia = 1,
                Caminho = string.Empty,
                Banda = 0
            };
            _db.InstanciasAcesso.Add(instancia);
            await _db.SaveChangesAsync();
        }
        return instancia;
    }

    private async Task<int> ObterProximaPosicaoAsync(long estacaoEntregaId)
    {
        var posicoes = await _db.InterfacesPorta
            .AsNoTracking()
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

