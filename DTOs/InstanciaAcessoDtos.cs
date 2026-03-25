using System.ComponentModel.DataAnnotations;

namespace EstacaoMovelClaro.DTOs;

/// <summary>
/// DTO de leitura de InstanciaAcesso.
/// </summary>
public class InstanciaAcessoDto
{
    public long Id { get; set; }
    public int NumeroInstancia { get; set; }
    public string Caminho { get; set; } = string.Empty;
    public decimal Banda { get; set; }
    public long EstacaoEntregaId { get; set; }

    // Relacionamento opcional
    public EstacaoEntregaLookupDto? EstacaoEntrega { get; set; }
}

/// <summary>
/// DTO de criação de InstanciaAcesso.
/// </summary>
public class InstanciaAcessoCreateDto
{
    [Required]
    public int NumeroInstancia { get; set; }

    [Required]
    public string Caminho { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Banda { get; set; }

    [Required]
    public long EstacaoEntregaId { get; set; }
}

/// <summary>
/// DTO de atualização de InstanciaAcesso.
/// </summary>
public class InstanciaAcessoUpdateDto
{
    [Required]
    public int NumeroInstancia { get; set; }

    [Required]
    public string Caminho { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Banda { get; set; }

    [Required]
    public long EstacaoEntregaId { get; set; }
}
