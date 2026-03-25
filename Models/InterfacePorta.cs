namespace EstacaoMovelClaro.Models;

/// <summary>
/// Porta/interface de rede ligada a uma instância de acesso.
/// </summary>
public class InterfacePorta
{
    public long Id { get; set; }

    // Identificador da porta
    public string Porta { get; set; } = string.Empty;

    // Posição física
    public string Posicao { get; set; } = string.Empty;

    // Posição ZTE (quando aplicável)
    public string? PosZte { get; set; }

    // Endereço IP associado
    public string Ip { get; set; } = string.Empty;

    // FK para InstanciaAcesso
    public long InstanciaAcessoId { get; set; }
    public InstanciaAcesso? InstanciaAcesso { get; set; }

    // Relação 1 -> 0..* com Designacao
    public List<Designacao> Designacoes { get; set; } = new();
}
