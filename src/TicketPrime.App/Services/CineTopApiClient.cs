using System.Net.Http.Json;
using CineTop.App.Models;

namespace CineTop.App.Services;

public class CineTopApiClient(HttpClient httpClient)
{
    public async Task<AuthResponseViewModel> RegisterUserAsync(UserCreateRequest request)
    {
        return await PostJsonAsync<UserCreateRequest, AuthResponseViewModel>("api/auth/usuarios/cadastro", request);
    }

    public async Task<AuthResponseViewModel> LoginUserAsync(UserLoginRequest request)
    {
        return await PostJsonAsync<UserLoginRequest, AuthResponseViewModel>("api/auth/usuarios/login", request);
    }

    public async Task<AuthResponseViewModel> LoginAdminAsync(AdminLoginRequest request)
    {
        return await PostJsonAsync<AdminLoginRequest, AuthResponseViewModel>("api/auth/admin/login", request);
    }

    public async Task<PasswordResetResponseViewModel> RequestPasswordResetCodeAsync(PasswordResetRequestViewModel request)
    {
        return await PostJsonAsync<PasswordResetRequestViewModel, PasswordResetResponseViewModel>("api/auth/usuarios/redefinir-senha/solicitar", request);
    }

    public async Task<PasswordResetResponseViewModel> ConfirmPasswordResetAsync(PasswordResetConfirmViewModel request)
    {
        return await PostJsonAsync<PasswordResetConfirmViewModel, PasswordResetResponseViewModel>("api/auth/usuarios/redefinir-senha/confirmar", request);
    }

    public async Task<List<FilmeViewModel>> GetFilmesAsync()
    {
        return await httpClient.GetFromJsonAsync<List<FilmeViewModel>>("api/filmes") ?? [];
    }

    public async Task<FilmeViewModel?> GetFilmeByIdAsync(int id)
    {
        return await httpClient.GetFromJsonAsync<FilmeViewModel>($"api/filmes/{id}");
    }

    public async Task<SeatAvailabilityViewModel> GetOccupiedSeatsAsync(int id)
    {
        return await httpClient.GetFromJsonAsync<SeatAvailabilityViewModel>($"api/filmes/{id}/assentos-ocupados")
            ?? new SeatAvailabilityViewModel { EventoId = id };
    }

    public async Task<List<FilmeViewModel>> GetAdminFilmesAsync(string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Get, "api/admin/filmes");
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        if (!response.IsSuccessStatusCode)
            return [];

        return await response.Content.ReadFromJsonAsync<List<FilmeViewModel>>() ?? [];
    }

    public async Task<ApiResult> CreateFilmeAsync(FilmeCreateRequest request, string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, "api/filmes")
        {
            Content = JsonContent.Create(request)
        };
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        var content = await response.Content.ReadAsStringAsync();

        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            Message = TrimMessage(content, response.IsSuccessStatusCode ? "Filme cadastrado com sucesso." : "Não foi possível cadastrar o filme.")
        };
    }

    public async Task<ApiResult> CreateCouponAsync(CouponCreateRequest request, string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, "api/cupons")
        {
            Content = JsonContent.Create(request)
        };
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        var content = await response.Content.ReadAsStringAsync();

        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            Message = TrimMessage(content, response.IsSuccessStatusCode ? "Cupom criado com sucesso." : "Não foi possível criar o cupom.")
        };
    }

    public async Task<List<CouponViewModel>> GetAdminCouponsAsync(string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Get, "api/admin/cupons");
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        if (!response.IsSuccessStatusCode)
            return [];

        return await response.Content.ReadFromJsonAsync<List<CouponViewModel>>() ?? [];
    }

    public async Task<List<AdminSaleViewModel>> GetAdminSalesAsync(string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Get, "api/admin/vendas");
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        if (!response.IsSuccessStatusCode)
            return [];

        return await response.Content.ReadFromJsonAsync<List<AdminSaleViewModel>>() ?? [];
    }

    public async Task<List<GenreViewModel>> GetAdminGenresAsync(string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Get, "api/admin/generos");
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        if (!response.IsSuccessStatusCode)
            return [];

        return await response.Content.ReadFromJsonAsync<List<GenreViewModel>>() ?? [];
    }

    public async Task<ApiResult> CreateGenreAsync(GenreCreateRequest request, string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, "api/admin/generos")
        {
            Content = JsonContent.Create(request)
        };
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        var content = await response.Content.ReadAsStringAsync();

        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            Message = TrimMessage(content, response.IsSuccessStatusCode ? "Gênero criado com sucesso." : "Não foi possível criar o gênero.")
        };
    }

    public async Task<ApiResult> UpdateGenreAsync(string nomeAtual, GenreCreateRequest request, string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Put, $"api/admin/generos/{Uri.EscapeDataString(nomeAtual)}")
        {
            Content = JsonContent.Create(request)
        };
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        var content = await response.Content.ReadAsStringAsync();

        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            Message = TrimMessage(content, response.IsSuccessStatusCode ? "Gênero atualizado com sucesso." : "Não foi possível atualizar o gênero.")
        };
    }

    public async Task<ApiResult> DeleteGenreAsync(string nome, string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Delete, $"api/admin/generos/{Uri.EscapeDataString(nome)}");
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        var content = await response.Content.ReadAsStringAsync();

        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            Message = TrimMessage(content, response.IsSuccessStatusCode ? "Gênero removido com sucesso." : "Não foi possível remover o gênero.")
        };
    }

    public async Task<List<CityViewModel>> GetAdminCitiesAsync(string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Get, "api/admin/cidades");
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        if (!response.IsSuccessStatusCode)
            return [];

        return await response.Content.ReadFromJsonAsync<List<CityViewModel>>() ?? [];
    }

    public async Task<ApiResult> CreateCityAsync(CityCreateRequest request, string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Post, "api/admin/cidades")
        {
            Content = JsonContent.Create(request)
        };
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        var content = await response.Content.ReadAsStringAsync();

        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            Message = TrimMessage(content, response.IsSuccessStatusCode ? "Cidade criada com sucesso." : "Não foi possível criar a cidade.")
        };
    }

    public async Task<ApiResult> UpdateCityAsync(string nomeAtual, CityCreateRequest request, string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Put, $"api/admin/cidades/{Uri.EscapeDataString(nomeAtual)}")
        {
            Content = JsonContent.Create(request)
        };
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        var content = await response.Content.ReadAsStringAsync();

        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            Message = TrimMessage(content, response.IsSuccessStatusCode ? "Cidade atualizada com sucesso." : "Não foi possível atualizar a cidade.")
        };
    }

    public async Task<ApiResult> DeleteCityAsync(string nome, string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Delete, $"api/admin/cidades/{Uri.EscapeDataString(nome)}");
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        var content = await response.Content.ReadAsStringAsync();

        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            Message = TrimMessage(content, response.IsSuccessStatusCode ? "Cidade removida com sucesso." : "Não foi possível remover a cidade.")
        };
    }

    public async Task<ApiResult> UpdateCouponAsync(string codigo, CouponCreateRequest request, string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Put, $"api/admin/cupons/{Uri.EscapeDataString(codigo)}")
        {
            Content = JsonContent.Create(request)
        };
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        var content = await response.Content.ReadAsStringAsync();

        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            Message = TrimMessage(content, response.IsSuccessStatusCode ? "Cupom atualizado com sucesso." : "Não foi possível atualizar o cupom.")
        };
    }

    public async Task<ApiResult> DeleteCouponAsync(string codigo, string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Delete, $"api/admin/cupons/{Uri.EscapeDataString(codigo)}");
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        var content = await response.Content.ReadAsStringAsync();

        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            Message = TrimMessage(content, response.IsSuccessStatusCode ? "Cupom removido com sucesso." : "Não foi possível remover o cupom.")
        };
    }

    public async Task<ApiResult> UpdateFilmeAsync(int id, AdminFilmeUpdateRequest request, string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Put, $"api/admin/filmes/{id}")
        {
            Content = JsonContent.Create(request)
        };
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        var content = await response.Content.ReadAsStringAsync();

        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            Message = TrimMessage(content, response.IsSuccessStatusCode ? "Filme atualizado com sucesso." : "Não foi possível atualizar o filme.")
        };
    }

    public async Task<ApiResult> DeleteFilmeAsync(int id, string adminToken)
    {
        using var message = new HttpRequestMessage(HttpMethod.Delete, $"api/admin/filmes/{id}");
        message.Headers.Add("X-Admin-Token", adminToken);

        var response = await httpClient.SendAsync(message);
        var content = await response.Content.ReadAsStringAsync();

        return new ApiResult
        {
            Success = response.IsSuccessStatusCode,
            Message = TrimMessage(content, response.IsSuccessStatusCode ? "Filme removido com sucesso." : "Não foi possível remover o filme.")
        };
    }

    public async Task<ReservationCheckoutResponseViewModel> CheckoutReservationsAsync(ReservationCheckoutRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("api/reservas", request);
        var payload = await response.Content.ReadFromJsonAsync<ReservationCheckoutResponseViewModel>();

        if (payload is not null)
        {
            payload.Sucesso = response.IsSuccessStatusCode && payload.Sucesso;

            if (string.IsNullOrWhiteSpace(payload.Mensagem))
            {
                payload.Mensagem = response.IsSuccessStatusCode
                    ? "Compra concluída com sucesso."
                    : "Não foi possível concluir a compra.";
            }

            return payload;
        }

        var content = await response.Content.ReadAsStringAsync();
        return new ReservationCheckoutResponseViewModel
        {
            Sucesso = false,
            Mensagem = TrimMessage(content, "Não foi possível concluir a compra.")
        };
    }

    public async Task<ReservationCheckoutResponseViewModel> PreviewCouponAsync(ReservationCheckoutRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("api/cupons/preview", request);
        var payload = await response.Content.ReadFromJsonAsync<ReservationCheckoutResponseViewModel>();

        if (payload is not null)
        {
            payload.Sucesso = response.IsSuccessStatusCode && payload.Sucesso;

            if (string.IsNullOrWhiteSpace(payload.Mensagem))
            {
                payload.Mensagem = response.IsSuccessStatusCode
                    ? "Resumo calculado com sucesso."
                    : "Não foi possível validar o cupom.";
            }

            return payload;
        }

        var content = await response.Content.ReadAsStringAsync();
        return new ReservationCheckoutResponseViewModel
        {
            Sucesso = false,
            Mensagem = TrimMessage(content, "Não foi possível validar o cupom.")
        };
    }

    public async Task<List<ReservationViewModel>> GetReservationsAsync(string cpf)
    {
        return await httpClient.GetFromJsonAsync<List<ReservationViewModel>>($"api/reservas/{cpf}") ?? [];
    }

    public async Task<CustomerProfileViewModel?> GetUserProfileAsync(string cpf)
    {
        return await httpClient.GetFromJsonAsync<CustomerProfileViewModel>($"api/usuarios/{cpf}/perfil");
    }

    public async Task<ApiResult<CustomerProfileViewModel>> UpdateUserProfileAsync(string cpf, CustomerProfileViewModel request)
    {
        var response = await httpClient.PutAsJsonAsync($"api/usuarios/{cpf}/perfil", request);

        if (response.IsSuccessStatusCode)
        {
            var payload = await response.Content.ReadFromJsonAsync<CustomerProfileViewModel>();
            return new ApiResult<CustomerProfileViewModel>
            {
                Success = true,
                Message = "Perfil atualizado com sucesso.",
                Data = payload
            };
        }

        var content = await response.Content.ReadAsStringAsync();
        return new ApiResult<CustomerProfileViewModel>
        {
            Success = false,
            Message = TrimMessage(content, "Não foi possível atualizar o perfil.")
        };
    }

    private async Task<TResponse> PostJsonAsync<TRequest, TResponse>(string url, TRequest request)
        where TResponse : new()
    {
        var response = await httpClient.PostAsJsonAsync(url, request);

        if (response.IsSuccessStatusCode)
        {
            var payload = await response.Content.ReadFromJsonAsync<TResponse>();
            return payload ?? CreateSuccessResponse<TResponse>();
        }

        var content = await response.Content.ReadAsStringAsync();
        return CreateErrorResponse<TResponse>(TrimMessage(content, "Não foi possível concluir a operação."));
    }

    private static TResponse CreateSuccessResponse<TResponse>()
        where TResponse : new()
    {
        if (typeof(TResponse) == typeof(AuthResponseViewModel))
        {
            return (TResponse)(object)new AuthResponseViewModel
            {
                Sucesso = true,
                Mensagem = "Operação concluída."
            };
        }

        if (typeof(TResponse) == typeof(PasswordResetResponseViewModel))
        {
            return (TResponse)(object)new PasswordResetResponseViewModel
            {
                Sucesso = true,
                Mensagem = "Operação concluída."
            };
        }

        return new TResponse();
    }

    private static TResponse CreateErrorResponse<TResponse>(string message)
        where TResponse : new()
    {
        if (typeof(TResponse) == typeof(AuthResponseViewModel))
        {
            return (TResponse)(object)new AuthResponseViewModel
            {
                Sucesso = false,
                Mensagem = message
            };
        }

        if (typeof(TResponse) == typeof(PasswordResetResponseViewModel))
        {
            return (TResponse)(object)new PasswordResetResponseViewModel
            {
                Sucesso = false,
                Mensagem = message
            };
        }

        return new TResponse();
    }

    private static string TrimMessage(string rawMessage, string fallback)
    {
        if (string.IsNullOrWhiteSpace(rawMessage))
            return fallback;

        return rawMessage.Trim().Trim('"');
    }
}

public class ApiResult<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}
