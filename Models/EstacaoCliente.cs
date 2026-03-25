namespace EstacaoMovelClaro.Models;

/// <summary>
/// Estação do cliente (site do cliente) dentro de uma estação de entrega.
/// </summary>
public class EstacaoCliente
{
    public long Id { get; set; }

    // Código da estação do cliente
    public string Codigo { get; set; } = string.Empty;

    // FK para Cliente
    public long ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    // Relação 1 -> 0..* com Designacao
    public List<Designacao> Designacoes { get; set; } = new();
}
