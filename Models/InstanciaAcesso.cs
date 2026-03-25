namespace EstacaoMovelClaro.Models;

/// <summary>
/// Instância de acesso vinculada a uma estação de entrega.
/// </summary>
public class InstanciaAcesso
{
    public long Id { get; set; }

    // Número identificador da instância
    public int NumeroInstancia { get; set; }

    // Caminho físico/lógico
    public string Caminho { get; set; } = string.Empty;

    // Banda contratada
    public decimal Banda { get; set; }

    // FK para EstacaoEntrega
    public long EstacaoEntregaId { get; set; }
    public EstacaoEntrega? EstacaoEntrega { get; set; }

    // Relação 1 -> 0..* com InterfacePorta
    public List<InterfacePorta> InterfacesPorta { get; set; } = new();
}
