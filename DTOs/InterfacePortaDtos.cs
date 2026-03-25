using System.ComponentModel.DataAnnotations;

namespace EstacaoMovelClaro.DTOs;

/// <summary>
/// DTO de leitura de InterfacePorta.
/// </summary>
public class InterfacePortaDto
{
    public long Id { get; set; }
    public string Porta { get; set; } = string.Empty;
    public string Posicao { get; set; } = string.Empty;
    public string? PosZte { get; set; }
    public string Ip { get; set; } = string.Empty;
    public long InstanciaAcessoId { get; set; }

    // Relacionamento opcional
    public InstanciaAcessoLookupDto? InstanciaAcesso { get; set; }
}

/// <summary>
/// DTO de criação de InterfacePorta.
/// </summary>
public class InterfacePortaCreateDto
{
    [Required]
    public string Porta { get; set; } = string.Empty;

    public string? Posicao { get; set; }

    public string? PosZte { get; set; }

    [Required]
    public string Ip { get; set; } = string.Empty;

    [Required]
    public long InstanciaAcessoId { get; set; }
}

/// <summary>
/// DTO de atualização de InterfacePorta.
/// </summary>
public class InterfacePortaUpdateDto
{
    [Required]
    public string Porta { get; set; } = string.Empty;

    public string? Posicao { get; set; }

    public string? PosZte { get; set; }

    [Required]
    public string Ip { get; set; } = string.Empty;

    [Required]
    public long InstanciaAcessoId { get; set; }
}
