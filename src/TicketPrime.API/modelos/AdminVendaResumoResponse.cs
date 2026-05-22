namespace CineTop.API.modelos;

public class AdminVendaResumoResponse
{
    public int Id { get; set; }
    public string CodigoPedido { get; set; } = string.Empty;
    public string ClienteNome { get; set; } = string.Empty;
    public string ClienteEmail { get; set; } = string.Empty;
    public string ClienteCpf { get; set; } = string.Empty;
    public string FilmeNome { get; set; } = string.Empty;
    public DateTime DataSessao { get; set; }
    public string Sala { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public DateTime DataCompra { get; set; }
    public string FormaPagamento { get; set; } = string.Empty;
    public decimal ValorPago { get; set; }
    public int Quantidade { get; set; }
    public string StatusPagamento { get; set; } = string.Empty;
    public string Assentos { get; set; } = string.Empty;
    public string StatusIngresso { get; set; } = string.Empty;
    public string CupomUtilizado { get; set; } = string.Empty;
}
