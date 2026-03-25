using System.ComponentModel.DataAnnotations;

namespace EstacaoMovelClaro.DTOs;

/// <summary>
/// DTO de leitura de EstacaoCliente.
/// </summary>
public class EstacaoClienteDto
{
    public long Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public long ClienteId { get; set; }

    // Relacionamento opcional
    public ClienteLookupDto? Cliente { get; set; }
}

/// <summary>
/// DTO de criação de EstacaoCliente.
/// </summary>
public class EstacaoClienteCreateDto
{
    [Required]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    public long ClienteId { get; set; }
}

/// <summary>
/// DTO de atualização de EstacaoCliente.
/// </summary>
public class EstacaoClienteUpdateDto
{
    [Required]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    public long ClienteId { get; set; }
}
