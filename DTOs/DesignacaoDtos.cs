using System.ComponentModel.DataAnnotations;

namespace EstacaoMovelClaro.DTOs;

/// <summary>
/// DTO de leitura de Designacao.
/// </summary>
public class DesignacaoDto
{
    public long Id { get; set; }
    public DateOnly? Data { get; set; }
    public decimal? Vel { get; set; }
    public string? Oswf { get; set; }
    public string? Cir { get; set; }
    public string? DesignacaoTexto { get; set; }
    public long InterfacePortaId { get; set; }
    public long? ClienteId { get; set; }
    public long? EstacaoClienteId { get; set; }

    // Relacionamentos opcionais
    public InterfacePortaLookupDto? InterfacePorta { get; set; }
    public ClienteLookupDto? Cliente { get; set; }
    public EstacaoClienteLookupDto? EstacaoCliente { get; set; }
}

/// <summary>
/// DTO de criação de Designacao.
/// </summary>
public class DesignacaoCreateDto
{
    public DateOnly? Data { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? Vel { get; set; }

    public string? Oswf { get; set; }

    public string? Cir { get; set; }

    public string? DesignacaoTexto { get; set; }

    [Required]
    public long InterfacePortaId { get; set; }

    public long? ClienteId { get; set; }

    public string? ClienteNome { get; set; }

    public long? EstacaoClienteId { get; set; }

    public string? EstacaoClienteCodigo { get; set; }
}


/// <summary>
/// DTO de atualização de Designacao.
/// </summary>
public class DesignacaoUpdateDto
{
    public DateOnly? Data { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? Vel { get; set; }

    public string? Oswf { get; set; }

    public string? Cir { get; set; }

    public string? DesignacaoTexto { get; set; }

    public long? InterfacePortaId { get; set; }

    public long? ClienteId { get; set; }

    public string? ClienteNome { get; set; }

    public long? EstacaoClienteId { get; set; }

    public string? EstacaoClienteCodigo { get; set; }
}

