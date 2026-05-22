namespace CineTop.App.Models;

public class PasswordResetResponseViewModel : AuthResponseViewModel
{
    public string EmailDestinoMascarado { get; set; } = string.Empty;
    public string CodigoDesenvolvimento { get; set; } = string.Empty;
}
