using System.Security.Cryptography;
using System.Text;
using CineTop.API.modelos;

namespace CineTop.API;

public static class CineTopRules
{
    public static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    public static bool IsAdminCredential(string login, string senha, string adminLogin, string adminPassword)
    {
        return string.Equals(login, adminLogin, StringComparison.Ordinal) &&
               string.Equals(senha, adminPassword, StringComparison.Ordinal);
    }

    public static bool IsValidUserRegistration(UsuarioCadastroRequest request)
    {
        return !string.IsNullOrWhiteSpace(request.Cpf) &&
               !string.IsNullOrWhiteSpace(request.Nome) &&
               !string.IsNullOrWhiteSpace(request.Email) &&
               !string.IsNullOrWhiteSpace(request.Senha);
    }

    public static bool IsValidEvent(Filme filme)
    {
        return !string.IsNullOrWhiteSpace(filme.Nome) &&
               !string.IsNullOrWhiteSpace(filme.Sala) &&
               !string.IsNullOrWhiteSpace(filme.Cidade) &&
               !string.IsNullOrWhiteSpace(filme.Diretor) &&
               !string.IsNullOrWhiteSpace(filme.Genero) &&
               !string.IsNullOrWhiteSpace(filme.Classificacao) &&
               !string.IsNullOrWhiteSpace(filme.Sinopse) &&
               filme.CapacidadeTotal > 0 &&
               filme.PrecoPadrao >= 0 &&
               filme.DuracaoMinutos >= 30;
    }

    public static bool IsValidCoupon(Cupom cupom)
    {
        return !string.IsNullOrWhiteSpace(cupom.Codigo) &&
               cupom.PorcentagemDesconto > 0 &&
               cupom.ValorMinimoRegra >= 0;
    }

    public static bool IsValidCheckout(ReservaCheckoutRequest request)
    {
        return !string.IsNullOrWhiteSpace(request.UsuarioCpf) &&
               request.Itens.Count > 0 &&
               request.Itens.All(item =>
                   item.EventoId > 0 &&
                   item.Quantidade > 0 &&
                   item.Assentos.Count == item.Quantidade &&
                   item.Assentos.All(seat => !string.IsNullOrWhiteSpace(seat)));
    }
}
