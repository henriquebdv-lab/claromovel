namespace EstacaoMovelClaro.DTOs;

/// <summary>
/// Erro por linha durante importação.
/// </summary>
public class ImportacaoErroDto
{
    public int Linha { get; set; }
    public string Mensagem { get; set; } = string.Empty;
}

/// <summary>
/// Resumo da importação.
/// </summary>
public class ImportacaoResumoDto
{
    public int TotalLinhas { get; set; }
    public int TotalImportadas { get; set; }
    public int TotalComErro { get; set; }
    public List<ImportacaoErroDto> Erros { get; set; } = new();
}
