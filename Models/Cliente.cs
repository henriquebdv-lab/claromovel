namespace EstacaoMovelClaro.Models;

/// <summary>
/// Cliente final.
/// </summary>
public class Cliente
{
    public long Id { get; set; }

    // Nome do cliente
    public string Nome { get; set; } = string.Empty;

    // Relação 1 -> 0..* com EstacaoCliente
    public List<EstacaoCliente> EstacoesCliente { get; set; } = new();

    // Relação 1 -> 0..* com Designacao
    public List<Designacao> Designacoes { get; set; } = new();
}
