using ClosedXML.Excel;
using EstacaoMovelClaro.Data;
using EstacaoMovelClaro.DTOs;
using EstacaoMovelClaro.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Globalization;
using System.Text;
namespace EstacaoMovelClaro.Services;
public interface IExcelImportService
{
    Task<ImportacaoResumoDto> ImportarAsync(long estacaoEntregaId, IFormFile arquivo, CancellationToken ct);
}
/// <summary>
/// Serviço de importação de planilha Excel.
/// </summary>
public class ExcelImportService : IExcelImportService
{
    private readonly AppDbContext _db;
    private readonly ILogger<ExcelImportService> _logger;
    public ExcelImportService(AppDbContext db, ILogger<ExcelImportService> logger)
    {
        _db = db;
        _logger = logger;
    }
    public async Task<ImportacaoResumoDto> ImportarAsync(long estacaoEntregaId, IFormFile arquivo, CancellationToken ct)
    {
        var resultado = new ImportacaoResumoDto();
        _logger.LogInformation("ImportacaoExcel: arquivo={Nome}, tamanhoBytes={Tamanho}, contentType={ContentType}",
            arquivo.FileName, arquivo.Length, arquivo.ContentType);
        if (arquivo.Length == 0)
        {
            resultado.Erros.Add(new ImportacaoErroDto { Linha = 0, Mensagem = "Arquivo vazio" });
            resultado.TotalComErro = 1;
            return resultado;
        }
        using var stream = arquivo.OpenReadStream();
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheets.FirstOrDefault();
        if (worksheet is null)
        {
            resultado.Erros.Add(new ImportacaoErroDto { Linha = 0, Mensagem = "Planilha nao encontrada" });
            resultado.TotalComErro = 1;
            return resultado;
        }
        _logger.LogInformation("ImportacaoExcel: abas={Abas}, primeiraAba={Aba}",
            workbook.Worksheets.Count, worksheet.Name);
        var lastRowPreview = worksheet.LastRowUsed()?.RowNumber() ?? 1;
        var lastColPreview = worksheet.LastColumnUsed()?.ColumnNumber() ?? 0;
        _logger.LogInformation("ImportacaoExcel: lastRow={LastRow}, lastCol={LastCol}", lastRowPreview, lastColPreview);
        var totalLinhas = 0;
        if (lastColPreview > 0)
        {
            for (int r = 2; r <= lastRowPreview; r++)
            {
                var row = worksheet.Row(r);
                if (row.Cells(1, lastColPreview).Any(c => !c.IsEmpty()))
                    totalLinhas++;
            }
        }
        resultado.TotalLinhas = totalLinhas;
        _logger.LogInformation("ImportacaoExcel: totalLinhasLidas={Total}", totalLinhas);
        if (totalLinhas == 0)
        {
            resultado.Erros.Add(new ImportacaoErroDto { Linha = 0, Mensagem = "Nenhuma linha lida do Excel" });
            resultado.TotalComErro = 1;
        }
        return resultado;
    }
#if false

var estacaoEntrega = await _db.EstacoesEntrega
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == estacaoEntregaId, ct);
        if (estacaoEntrega is null)
        {
            resultado.Erros.Add(new ImportacaoErroDto { Linha = 0, Mensagem = "EstacaoEntrega não encontrada" });
            resultado.TotalComErro = 1;
            return resultado;
        }
        using var stream = arquivo.OpenReadStream();
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheet(1);
        var headerRow = worksheet.Row(1);
        var lastCol = worksheet.LastColumnUsed()?.ColumnNumber() ?? 0;
        var colunas = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (int c = 1; c <= lastCol; c++)
        {
            var texto = headerRow.Cell(c).GetString();
            if (string.IsNullOrWhiteSpace(texto))
                continue;
            var chave = NormalizarCabecalho(texto);
            if (!colunas.ContainsKey(chave))
                colunas[chave] = c;
        }
        var obrigatorias = new[] { "PORTA", "POSICAO", "POSZTE", "IP", "CLIENTE", "ESTACAO", "DATA", "VEL", "OSWF", "CIR", "DESIGNACAO" };
        var faltando = obrigatorias.Where(o => !colunas.ContainsKey(o)).ToList();
        if (faltando.Count > 0)
        {
            resultado.Erros.Add(new ImportacaoErroDto
            {
                Linha = 0,
                Mensagem = "Colunas obrigatórias ausentes: " + string.Join(", ", faltando)
            });
            resultado.TotalComErro = 1;
            return resultado;
        }
        var culturaPt = CultureInfo.GetCultureInfo("pt-BR");
        var culturaInv = CultureInfo.InvariantCulture;
        var cacheClientes = new Dictionary<string, Cliente>(StringComparer.OrdinalIgnoreCase);
        var cacheEstacoesCliente = new Dictionary<string, EstacaoCliente>(StringComparer.OrdinalIgnoreCase);
        var cacheInterfaces = new Dictionary<string, InterfacePorta>(StringComparer.OrdinalIgnoreCase);
        InterfacePorta? ultimaInterface = null;
        var instancia = await _db.InstanciasAcesso
            .FirstOrDefaultAsync(i => i.EstacaoEntregaId == estacaoEntregaId && i.NumeroInstancia == 1, ct);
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
            await _db.SaveChangesAsync(ct);
        }
        var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 1;
        for (int r = 2; r <= lastRow; r++)
        {
            var row = worksheet.Row(r);
            var porta = GetString(row, colunas["PORTA"]);
            var posicao = GetString(row, colunas["POSICAO"]);
            var posZte = GetString(row, colunas["POSZTE"]);
            var ip = GetString(row, colunas["IP"]);
            var clienteNome = GetString(row, colunas["CLIENTE"]);
            var estacaoCodigo = GetString(row, colunas["ESTACAO"]);
            var oswf = GetString(row, colunas["OSWF"]);
            var cir = GetString(row, colunas["CIR"]);
            var designacaoTexto = GetString(row, colunas["DESIGNACAO"]);
            var dataCell = row.Cell(colunas["DATA"]);
            var velCell = row.Cell(colunas["VEL"]);
            if (LinhaVazia(porta, posicao, posZte, ip, clienteNome, estacaoCodigo, oswf, cir, designacaoTexto, dataCell, velCell))
                continue;
            resultado.TotalLinhas++;
            if (string.IsNullOrWhiteSpace(clienteNome))
            {
                AdicionarErro(resultado, r, "CLIENTE vazio");
                continue;
            }
            if (string.IsNullOrWhiteSpace(estacaoCodigo))
            {
                AdicionarErro(resultado, r, "ESTAÇÃO vazia");
                continue;
            }
            if (!TryGetDate(dataCell, culturaPt, culturaInv, out var data))
            {
                AdicionarErro(resultado, r, "DATA inválida");
                continue;
            }
            if (!TryGetDecimal(velCell, culturaPt, culturaInv, out var vel))
            {
                AdicionarErro(resultado, r, "VEL inválida");
                continue;
            }
            InterfacePorta interfacePorta;
            if (string.IsNullOrWhiteSpace(porta) && string.IsNullOrWhiteSpace(posicao))
            {
                if (ultimaInterface is null)
                {
                    AdicionarErro(resultado, r, "PORTA/POSIÇÃO vazias e não há interface anterior");
                    continue;
                }
                interfacePorta = ultimaInterface;
            }
            else
            {
                var chaveInterface = GerarChaveInterface(instancia.Id, porta, posicao, posZte);
                if (cacheInterfaces.TryGetValue(chaveInterface, out var cachedInterface))
                {
                    interfacePorta = cachedInterface!;
                }
                else
                {
                    var encontrada = await _db.InterfacesPorta
                        .FirstOrDefaultAsync(i => i.InstanciaAcessoId == instancia.Id
                                              && i.Porta == porta
                                              && i.Posicao == posicao
                                              && i.PosZte == posZte, ct);
                    if (encontrada is null)
                    {
                        interfacePorta = new InterfacePorta
                        {
                            InstanciaAcessoId = instancia.Id,
                            Porta = porta,
                            Posicao = posicao,
                            PosZte = posZte,
                            Ip = ip ?? string.Empty
                        };
                        _db.InterfacesPorta.Add(interfacePorta);
                    }
                    else
                    {
                        interfacePorta = encontrada;
                    }
                    cacheInterfaces[chaveInterface] = interfacePorta;
                }
                // IP é atualizável (não faz parte da chave)
                if (!string.IsNullOrWhiteSpace(ip) && (string.IsNullOrWhiteSpace(interfacePorta.Ip) || interfacePorta.Ip != ip))
                {
                    interfacePorta.Ip = ip;
                }
            }
            ultimaInterface = interfacePorta;
            if (!cacheClientes.TryGetValue(clienteNome, out var cliente))
            {
                cliente = await _db.Clientes.FirstOrDefaultAsync(c => c.Nome == clienteNome, ct);
                if (cliente is null)
                {
                    cliente = new Cliente { Nome = clienteNome };
                    _db.Clientes.Add(cliente);
                }
                cacheClientes[clienteNome] = cliente;
            }
            var chaveEstacaoCliente = $"{cliente.Id}|{estacaoCodigo}";
            if (!cacheEstacoesCliente.TryGetValue(chaveEstacaoCliente, out var estacaoCliente))
            {
                estacaoCliente = await _db.EstacoesCliente
                    .FirstOrDefaultAsync(ec => ec.Codigo == estacaoCodigo && ec.ClienteId == cliente.Id, ct);
                if (estacaoCliente is null)
                {
                    estacaoCliente = new EstacaoCliente
                    {
                        Codigo = estacaoCodigo,
                        Cliente = cliente
                    };
                    _db.EstacoesCliente.Add(estacaoCliente);
                }
                cacheEstacoesCliente[chaveEstacaoCliente] = estacaoCliente;
            }
            var designacao = new Designacao
            {
                Data = data,
                Vel = vel,
                Oswf = oswf,
                Cir = cir,
                DesignacaoTexto = designacaoTexto,
                InterfacePorta = interfacePorta,
                Cliente = cliente,
                EstacaoCliente = estacaoCliente
            };
            _db.Designacoes.Add(designacao);
            resultado.TotalImportadas++;
        }
        await _db.SaveChangesAsync(ct);
        resultado.TotalComErro = resultado.Erros.Count;
        return resultado;
    }
#endif

    private static bool LinhaVazia(string porta, string posicao, string posZte, string ip, string cliente, string estacao, string oswf, string cir, string designacao, IXLCell dataCell, IXLCell velCell)
    {
        return string.IsNullOrWhiteSpace(porta)
            && string.IsNullOrWhiteSpace(posicao)
            && string.IsNullOrWhiteSpace(posZte)
            && string.IsNullOrWhiteSpace(ip)
            && string.IsNullOrWhiteSpace(cliente)
            && string.IsNullOrWhiteSpace(estacao)
            && string.IsNullOrWhiteSpace(oswf)
            && string.IsNullOrWhiteSpace(cir)
            && string.IsNullOrWhiteSpace(designacao)
            && dataCell.IsEmpty()
            && velCell.IsEmpty();
    }
    private static string GetString(IXLRow row, int col)
    {
        return row.Cell(col).GetString().Trim();
    }
    private static bool TryGetDate(IXLCell cell, CultureInfo pt, CultureInfo inv, out DateOnly data)
    {
        data = default;
        if (cell.TryGetValue<DateTime>(out var dt))
        {
            data = DateOnly.FromDateTime(dt);
            return true;
        }
        var texto = cell.GetString();
        if (DateTime.TryParse(texto, pt, DateTimeStyles.None, out dt) || DateTime.TryParse(texto, inv, DateTimeStyles.None, out dt))
        {
            data = DateOnly.FromDateTime(dt);
            return true;
        }
        return false;
    }
    private static bool TryGetDecimal(IXLCell cell, CultureInfo pt, CultureInfo inv, out decimal valor)
    {
        valor = 0;
        if (cell.TryGetValue<double>(out var dbl))
        {
            valor = Convert.ToDecimal(dbl, inv);
            return true;
        }
        var texto = cell.GetString();
        return decimal.TryParse(texto, NumberStyles.Any, pt, out valor)
            || decimal.TryParse(texto, NumberStyles.Any, inv, out valor);
    }
    private static string NormalizarCabecalho(string texto)
    {
        var normalized = texto.Trim().ToUpperInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(c);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                if (!char.IsWhiteSpace(c))
                    sb.Append(c);
            }
        }
        return sb.ToString();
    }
    private static string GerarChaveInterface(long instanciaId, string porta, string posicao, string posZte)
    {
        return $"{instanciaId}|{porta}|{posicao}|{posZte}";
    }
    private static void AdicionarErro(ImportacaoResumoDto resultado, int linha, string mensagem)
    {
        resultado.Erros.Add(new ImportacaoErroDto { Linha = linha, Mensagem = mensagem });
    }
}
