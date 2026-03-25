namespace EstacaoMovelClaro.Models;

/// <summary>
/// Representa uma cidade.
/// </summary>
public class Cidade
{
    public long Id { get; set; }

    // Código curto da cidade (ex.: 4 caracteres)
    public string Codigo { get; set; } = string.Empty;

    // Nome descritivo da cidade
    public string Nome { get; set; } = string.Empty;

    // Relação 1 -> 0..* com EstacaoEntrega
    public List<EstacaoEntrega> EstacoesEntrega { get; set; } = new();
}
