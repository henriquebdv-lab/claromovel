namespace EstacaoMovelClaro.Models;

/// <summary>
/// Estação de entrega associada a uma cidade.
/// </summary>
public class EstacaoEntrega
{
    public long Id { get; set; }

    // Nome da estação
    public string Nome { get; set; } = string.Empty;

    // FK para Cidade
    public long CidadeId { get; set; }
    public Cidade? Cidade { get; set; }

    // Relação 1 -> 1..* com InstanciaAcesso
    public List<InstanciaAcesso> InstanciasAcesso { get; set; } = new();
}
