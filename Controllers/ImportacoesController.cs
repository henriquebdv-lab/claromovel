using System;
using System.Linq;
using EstacaoMovelClaro.DTOs;
using EstacaoMovelClaro.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace EstacaoMovelClaro.Controllers;

/// <summary>
/// Endpoint de importacao de planilhas.
/// </summary>
[ApiController]
[Route("api/estacoesentrega/{estacaoEntregaId:long}/importar")]
public class ImportacoesController : ControllerBase
{
    private readonly IExcelImportService _importService;
    private readonly ILogger<ImportacoesController> _logger;

    public ImportacoesController(IExcelImportService importService, ILogger<ImportacoesController> logger)
    {
        _importService = importService;
        _logger = logger;
    }

    // POST: api/estacoesentrega/{estacaoEntregaId}/importar
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(50_000_000)]
    public async Task<ActionResult<ImportacaoResumoDto>> Importar(long estacaoEntregaId, [FromForm] ImportacaoUploadDto dto, CancellationToken ct)
    {
        _logger.LogInformation("Importacao: ContentType={ContentType}, HasFormContentType={HasForm}",
            Request.ContentType, Request.HasFormContentType);

        if (!Request.HasFormContentType)
        {
            return BadRequest(new { erro = "Content-Type deve ser multipart/form-data" });
        }

        var arquivos = Request.Form.Files;
        if (arquivos is not null)
        {
            _logger.LogInformation("Importacao: arquivos recebidos={Count}, nomes=[{Nomes}]",
                arquivos.Count, string.Join(", ", arquivos.Select(f => f.Name)));
        }

        if (dto is null || dto.Arquivo is null)
            return BadRequest(new { erro = "Arquivo nao enviado" });

        _logger.LogInformation("Importacao: campo={Campo}, nomeArquivo={Nome}, tamanhoBytes={Tamanho}, contentType={ContentType}",
            dto.Arquivo.Name, dto.Arquivo.FileName, dto.Arquivo.Length, dto.Arquivo.ContentType);

        if (!string.Equals(dto.Arquivo.Name, nameof(ImportacaoUploadDto.Arquivo), StringComparison.Ordinal))
        {
            _logger.LogWarning("Importacao: nome do campo incorreto. Esperado={Esperado}, Recebido={Recebido}",
                nameof(ImportacaoUploadDto.Arquivo), dto.Arquivo.Name);
        }

        var resultado = await _importService.ImportarAsync(estacaoEntregaId, dto.Arquivo, ct);
        return Ok(resultado);
    }
}
