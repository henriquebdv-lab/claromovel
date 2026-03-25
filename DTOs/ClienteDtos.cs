using System.ComponentModel.DataAnnotations;

namespace EstacaoMovelClaro.DTOs;

/// <summary>
/// DTO de leitura de Cliente.
/// </summary>
public class ClienteDto
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    // Relacionamentos opcionais
    public List<EstacaoClienteLookupDto>? EstacoesCliente { get; set; }
}

/// <summary>
/// DTO de criação de Cliente.
/// </summary>
public class ClienteCreateDto
{
    [Required]
    public string Nome { get; set; } = string.Empty;
}

/// <summary>
/// DTO de atualização de Cliente.
/// </summary>
public class ClienteUpdateDto
{
    [Required]
    public string Nome { get; set; } = string.Empty;
}
