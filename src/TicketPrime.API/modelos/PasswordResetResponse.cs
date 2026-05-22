namespace CineTop.API.modelos;

public class PasswordResetResponse
{
    public bool Sucesso { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public string EmailDestinoMascarado { get; set; } = string.Empty;
    public string CodigoDesenvolvimento { get; set; } = string.Empty;
}
