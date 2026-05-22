namespace CineTop.API.modelos;

public class PasswordResetConfirmRequest
{
    public string Login { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string NovaSenha { get; set; } = string.Empty;
}
