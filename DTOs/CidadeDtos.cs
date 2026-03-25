using System.ComponentModel.DataAnnotations;

namespace EstacaoMovelClaro.DTOs;

/// <summary>
/// DTO de leitura de Cidade.
/// </summary>
public class CidadeDto
{
    public long Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;

    // Relacionamentos opcionais (carregar quando includeRelated=true)
    public List<EstacaoEntregaLookupDto>? EstacoesEntrega { get; set; }
}

/// <summary>
/// DTO de criação de Cidade.
/// </summary>
public class CidadeCreateDto
{
    [Required]
    [MaxLength(4)]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    public string Nome { get; set; } = string.Empty;
}

/// <summary>
/// DTO de atualização de Cidade.
/// </summary>
public class CidadeUpdateDto
{
    [Required]
    [MaxLength(4)]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    public string Nome { get; set; } = string.Empty;
}
