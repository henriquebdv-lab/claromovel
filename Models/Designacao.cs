namespace EstacaoMovelClaro.Models;

/// <summary>
/// Designação do circuito/interface para um cliente.
/// </summary>
public class Designacao
{
    public long Id { get; set; }

    // Data da designação
    public DateOnly? Data { get; set; }

    // Velocidade (ex.: Mbps)
    public decimal? Vel { get; set; }

    // Ordem de serviço (WF) - opcional
    public string? Oswf { get; set; }

    // Circuito (CIR)
    public string? Cir { get; set; }

    // Texto da designação
    public string? DesignacaoTexto { get; set; }

    // FK para InterfacePorta
    public long InterfacePortaId { get; set; }
    public InterfacePorta? InterfacePorta { get; set; }

    // FK para Cliente
    public long? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    // FK para EstacaoCliente
    public long? EstacaoClienteId { get; set; }
    public EstacaoCliente? EstacaoCliente { get; set; }
}
