namespace CineTop.API.modelos;

public class ReservaCheckoutRequest
{
    public string UsuarioCpf { get; set; } = string.Empty;
    public string? CupomCodigo { get; set; }
    public string FormaPagamento { get; set; } = "PIX";
    public List<ReservaCheckoutItemRequest> Itens { get; set; } = [];
}
