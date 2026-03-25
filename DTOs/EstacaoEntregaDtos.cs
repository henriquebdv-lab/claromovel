using System.ComponentModel.DataAnnotations;

namespace EstacaoMovelClaro.DTOs;

/// <summary>
/// DTO de leitura de EstacaoEntrega.
/// </summary>
public class EstacaoEntregaDto
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public long CidadeId { get; set; }

    // Relacionamento opcional
    public CidadeLookupDto? Cidade { get; set; }
}

/// <summary>
/// DTO de criação de EstacaoEntrega.
/// </summary>
public class EstacaoEntregaCreateDto
{
    [Required]
    public string Nome { get; set; } = string.Empty;

    [Required]
    public long CidadeId { get; set; }
}

/// <summary>
/// DTO de atualização de EstacaoEntrega.
/// </summary>
public class EstacaoEntregaUpdateDto
{
    [Required]
    public string Nome { get; set; } = string.Empty;

    [Required]
    public long CidadeId { get; set; }
}
