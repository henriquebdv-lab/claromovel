namespace EstacaoMovelClaro.DTOs;

public class PlanilhaResumoCidadeDto
{
    public long Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public List<PlanilhaResumoEstacaoDto> EstacoesEntrega { get; set; } = new();
}

public class PlanilhaResumoEstacaoDto
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal BandaTotal { get; set; }
    public decimal TotalEmUso { get; set; }
}
