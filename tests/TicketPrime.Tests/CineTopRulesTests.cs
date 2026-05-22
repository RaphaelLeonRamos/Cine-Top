using CineTop.API;
using CineTop.API.modelos;

namespace CineTop.Tests;

public class CineTopRulesTests
{
    [Fact]
    public void HashPassword_ShouldReturnDeterministicSha256()
    {
        var expected = "8C6976E5B5410415BDE908BD4DEE15DFB167A9C873FC4BB8A81F6F2AB448A918";

        var actual = CineTopRules.HashPassword("admin");

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void IsAdminCredential_ShouldReturnTrue_ForConfiguredAdmin()
    {
        var actual = CineTopRules.IsAdminCredential("admin", "admin", "admin", "admin");

        Assert.True(actual);
    }

    [Fact]
    public void IsAdminCredential_ShouldReturnFalse_ForWrongPassword()
    {
        var actual = CineTopRules.IsAdminCredential("admin", "1234", "admin", "admin");

        Assert.False(actual);
    }

    [Fact]
    public void IsValidUserRegistration_ShouldReturnFalse_WhenPasswordIsMissing()
    {
        var request = new UsuarioCadastroRequest
        {
            Cpf = "12345678900",
            Nome = "Raphael",
            Email = "raphael@email.com",
            Senha = ""
        };

        var actual = CineTopRules.IsValidUserRegistration(request);

        Assert.False(actual);
    }

    [Fact]
    public void IsValidEvent_ShouldReturnTrue_ForCompleteMovie()
    {
        var evento = new Filme
        {
            Nome = "Horizonte Final",
            Sala = "Sala 5 - Prime",
            Cidade = "Sao Paulo",
            Diretor = "Ana Martins",
            Genero = "Drama",
            CapacidadeTotal = 180,
            DataSessao = new DateTime(2026, 6, 20, 17, 0, 0),
            PrecoPadrao = 39.90m,
            DuracaoMinutos = 128,
            Classificacao = "14 anos",
            Sinopse = "Um drama sobre escolhas, tempo e reconciliação.",
            ImagemUrl = "https://images.example.com/movie.jpg"
        };

        var actual = CineTopRules.IsValidEvent(evento);

        Assert.True(actual);
    }

    [Fact]
    public void IsValidEvent_ShouldReturnFalse_WhenDirectorIsMissing()
    {
        var evento = new Filme
        {
            Nome = "Cidade em Chamas",
            Sala = "Sala 2",
            Cidade = "Sao Paulo",
            Diretor = "",
            Genero = "Acao",
            CapacidadeTotal = 220,
            DataSessao = new DateTime(2026, 8, 8, 20, 30, 0),
            PrecoPadrao = 32.90m,
            DuracaoMinutos = 118,
            Classificacao = "16 anos",
            Sinopse = "Uma operacao policial vira uma corrida contra o tempo."
        };

        var actual = CineTopRules.IsValidEvent(evento);

        Assert.False(actual);
    }

    [Fact]
    public void IsValidCoupon_ShouldReturnFalse_WhenDiscountIsZero()
    {
        var cupom = new Cupom
        {
            Codigo = "PROMO0",
            PorcentagemDesconto = 0,
            ValorMinimoRegra = 50
        };

        var actual = CineTopRules.IsValidCoupon(cupom);

        Assert.False(actual);
    }

    [Fact]
    public void IsValidCheckout_ShouldReturnTrue_ForValidReservationRequest()
    {
        var request = new ReservaCheckoutRequest
        {
            UsuarioCpf = "12345678900",
            CupomCodigo = "PROMO10",
            Itens =
            [
                new ReservaCheckoutItemRequest
                {
                    EventoId = 1,
                    Quantidade = 1,
                    Assentos = ["B12"]
                }
            ]
        };

        var actual = CineTopRules.IsValidCheckout(request);

        Assert.True(actual);
    }

    [Fact]
    public void IsValidCheckout_ShouldReturnFalse_WhenItemQuantityIsInvalid()
    {
        var request = new ReservaCheckoutRequest
        {
            UsuarioCpf = "12345678900",
            Itens =
            [
                new ReservaCheckoutItemRequest
                {
                    EventoId = 1,
                    Quantidade = 0
                }
            ]
        };

        var actual = CineTopRules.IsValidCheckout(request);

        Assert.False(actual);
    }
}
