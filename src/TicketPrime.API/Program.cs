using Dapper;
using Microsoft.Data.Sqlite;
using CineTop.API;
using CineTop.API.modelos;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var adminToken = builder.Configuration["AdminAccess:Token"];
if (string.IsNullOrWhiteSpace(adminToken))
{
    if (!builder.Environment.IsDevelopment())
        throw new InvalidOperationException("Configure a variável AdminAccess__Token no ambiente de produção.");

    adminToken = "cinetop-local-admin-token";
}
var adminLogin = builder.Configuration["AdminAccess:Login"];
var adminPassword = builder.Configuration["AdminAccess:Password"];
if (string.IsNullOrWhiteSpace(adminLogin) || string.IsNullOrWhiteSpace(adminPassword))
{
    if (!builder.Environment.IsDevelopment())
        throw new InvalidOperationException("Configure as variáveis AdminAccess__Login e AdminAccess__Password no ambiente de produção.");

    adminLogin = "admin";
    adminPassword = "admin";
}
var emailSmtpHost = builder.Configuration["Email:SmtpHost"];
var emailSmtpUser = builder.Configuration["Email:SmtpUser"];
var emailSmtpPassword = builder.Configuration["Email:SmtpPassword"];
var emailFromAddress = builder.Configuration["Email:FromAddress"];
var emailFromName = builder.Configuration["Email:FromName"] ?? "CineTop";
var emailSmtpPort = int.TryParse(builder.Configuration["Email:SmtpPort"], out var parsedSmtpPort) ? parsedSmtpPort : 587;
var emailUseSsl = !bool.TryParse(builder.Configuration["Email:UseSsl"], out var parsedUseSsl) || parsedUseSsl;
var canSendPasswordResetEmail = IsEmailSenderConfigured(emailSmtpHost, emailSmtpUser, emailSmtpPassword, emailFromAddress);
var allowPasswordResetDevCode = builder.Environment.IsDevelopment();

var configuredDbPath = builder.Configuration["Database:Path"];
var dbPath = string.IsNullOrWhiteSpace(configuredDbPath)
    ? Path.Combine(builder.Environment.ContentRootPath, "App_Data", "CineTop.db")
    : configuredDbPath;
var dbDirectory = Path.GetDirectoryName(dbPath);
if (!string.IsNullOrWhiteSpace(dbDirectory))
    Directory.CreateDirectory(dbDirectory);
var connectionString = $"Data Source={dbPath}";
var defaultGenres = new[]
{
    "Ação",
    "Animação",
    "Comédia",
    "Documentário",
    "Drama",
    "Ficção Científica",
    "Romance",
    "Suspense",
    "Terror"
};
var defaultCities = new[]
{
    "Belo Horizonte",
    "Rio de Janeiro",
    "São Paulo"
};
const string filmesSelectSql = @"
    SELECT
        Id,
        Nome,
        LocalEvento AS Sala,
        CidadeEvento AS Cidade,
        Artista AS Diretor,
        GeneroMusical AS Genero,
        CapacidadeTotal,
        DataEvento AS DataSessao,
        PrecoPadrao,
        COALESCE(DuracaoMinutos, 120) AS DuracaoMinutos,
        COALESCE(Classificacao, '14 anos') AS Classificacao,
        COALESCE(Sinopse, '') AS Sinopse,
        ImagemUrl
    FROM Eventos";

using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();

    connection.Execute("PRAGMA journal_mode = OFF; PRAGMA synchronous = OFF;");

    var cmd = connection.CreateCommand();
    cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS Usuarios (
            Cpf TEXT PRIMARY KEY,
            Nome TEXT NOT NULL,
            Email TEXT NOT NULL,
            SenhaHash TEXT NOT NULL DEFAULT '',
            Sobrenome TEXT NOT NULL DEFAULT '',
            PaisResidencia TEXT NOT NULL DEFAULT 'Brasil',
            TipoDocumento TEXT NOT NULL DEFAULT 'CPF',
            CodigoPais TEXT NOT NULL DEFAULT '+55',
            Telefone TEXT NOT NULL DEFAULT '',
            DataNascimento TEXT NULL,
            Sexo TEXT NOT NULL DEFAULT ''
        );

        CREATE TABLE IF NOT EXISTS Eventos (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Nome TEXT NOT NULL,
            LocalEvento TEXT NOT NULL DEFAULT '',
            CidadeEvento TEXT NOT NULL DEFAULT '',
            Artista TEXT NOT NULL DEFAULT '',
            GeneroMusical TEXT NOT NULL DEFAULT '',
            CapacidadeTotal INTEGER NOT NULL,
            DataEvento TEXT NOT NULL,
            PrecoPadrao REAL NOT NULL,
            DuracaoMinutos INTEGER NOT NULL DEFAULT 120,
            Classificacao TEXT NOT NULL DEFAULT '14 anos',
            Sinopse TEXT NOT NULL DEFAULT '',
            ImagemUrl TEXT
        );

        CREATE TABLE IF NOT EXISTS Cupons (
            Codigo TEXT PRIMARY KEY,
            PorcentagemDesconto REAL NOT NULL,
            ValorMinimoRegra REAL NOT NULL
        );

        CREATE TABLE IF NOT EXISTS GenerosCatalogo (
            Nome TEXT PRIMARY KEY
        );

        CREATE TABLE IF NOT EXISTS CidadesCatalogo (
            Nome TEXT PRIMARY KEY
        );

        CREATE TABLE IF NOT EXISTS Reservas (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            UsuarioCpf TEXT NOT NULL,
            EventoId INTEGER NOT NULL,
            CupomUtilizado TEXT NOT NULL DEFAULT '',
            Assentos TEXT NOT NULL DEFAULT '',
            Quantidade INTEGER NOT NULL DEFAULT 1,
            PrecoUnitario REAL NOT NULL DEFAULT 0,
            ValorFinalPago REAL NOT NULL,
            DataReserva TEXT NOT NULL DEFAULT '',
            FormaPagamento TEXT NOT NULL DEFAULT 'PIX',
            StatusPagamento TEXT NOT NULL DEFAULT 'Pago',
            StatusIngresso TEXT NOT NULL DEFAULT 'Válido'
        );

        CREATE TABLE IF NOT EXISTS PasswordResetCodes (
            UsuarioCpf TEXT PRIMARY KEY,
            Email TEXT NOT NULL,
            CodigoHash TEXT NOT NULL,
            ExpiraEmUtc TEXT NOT NULL,
            TentativasInvalidas INTEGER NOT NULL DEFAULT 0
        );
    ";
    cmd.ExecuteNonQuery();

    EnsureColumnExists(connection, "Usuarios", "SenhaHash", "TEXT NOT NULL DEFAULT ''");
    EnsureColumnExists(connection, "Usuarios", "Sobrenome", "TEXT NOT NULL DEFAULT ''");
    EnsureColumnExists(connection, "Usuarios", "PaisResidencia", "TEXT NOT NULL DEFAULT 'Brasil'");
    EnsureColumnExists(connection, "Usuarios", "TipoDocumento", "TEXT NOT NULL DEFAULT 'CPF'");
    EnsureColumnExists(connection, "Usuarios", "CodigoPais", "TEXT NOT NULL DEFAULT '+55'");
    EnsureColumnExists(connection, "Usuarios", "Telefone", "TEXT NOT NULL DEFAULT ''");
    EnsureColumnExists(connection, "Usuarios", "DataNascimento", "TEXT NULL");
    EnsureColumnExists(connection, "Usuarios", "Sexo", "TEXT NOT NULL DEFAULT ''");
    EnsureColumnExists(connection, "Eventos", "ImagemUrl", "TEXT");
    EnsureColumnExists(connection, "Eventos", "LocalEvento", "TEXT NOT NULL DEFAULT ''");
    EnsureColumnExists(connection, "Eventos", "CidadeEvento", "TEXT NOT NULL DEFAULT ''");
    EnsureColumnExists(connection, "Eventos", "Artista", "TEXT NOT NULL DEFAULT ''");
    EnsureColumnExists(connection, "Eventos", "GeneroMusical", "TEXT NOT NULL DEFAULT ''");
    EnsureColumnExists(connection, "Eventos", "DuracaoMinutos", "INTEGER NOT NULL DEFAULT 120");
    EnsureColumnExists(connection, "Eventos", "Classificacao", "TEXT NOT NULL DEFAULT '14 anos'");
    EnsureColumnExists(connection, "Eventos", "Sinopse", "TEXT NOT NULL DEFAULT ''");
    EnsureColumnExists(connection, "Reservas", "Quantidade", "INTEGER NOT NULL DEFAULT 1");
    EnsureColumnExists(connection, "Reservas", "PrecoUnitario", "REAL NOT NULL DEFAULT 0");
    EnsureColumnExists(connection, "Reservas", "DataReserva", "TEXT NOT NULL DEFAULT ''");
    EnsureColumnExists(connection, "Reservas", "Assentos", "TEXT NOT NULL DEFAULT ''");
    EnsureColumnExists(connection, "Reservas", "FormaPagamento", "TEXT NOT NULL DEFAULT 'PIX'");
    EnsureColumnExists(connection, "Reservas", "StatusPagamento", "TEXT NOT NULL DEFAULT 'Pago'");
    EnsureColumnExists(connection, "Reservas", "StatusIngresso", "TEXT NOT NULL DEFAULT 'Válido'");
    EnsureColumnExists(connection, "PasswordResetCodes", "TentativasInvalidas", "INTEGER NOT NULL DEFAULT 0");

    EnsureDemoFilmes(connection);
    EnsureDefaultGenres(connection, defaultGenres);
    EnsureDefaultCities(connection, defaultCities);
}

app.MapGet("/", () => "API funcionando!");

app.MapPost("/api/usuarios", (Usuario usuario) =>
{
    if (string.IsNullOrWhiteSpace(usuario.Cpf) ||
        string.IsNullOrWhiteSpace(usuario.Nome) ||
        string.IsNullOrWhiteSpace(usuario.Email))
    {
        return Results.BadRequest("Preencha CPF, nome e email.");
    }

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var cpfExiste = connection.ExecuteScalar<int>(
        "SELECT COUNT(*) FROM Usuarios WHERE Cpf = @cpf",
        new { cpf = usuario.Cpf });

    if (cpfExiste > 0)
        return Results.BadRequest("Já existe um usuário com este CPF.");

    connection.Execute(@"
        INSERT INTO Usuarios (Cpf, Nome, Email, SenhaHash)
        VALUES (@cpf, @nome, @email, @senhaHash)", new
    {
        cpf = usuario.Cpf,
        nome = usuario.Nome,
        email = usuario.Email,
        senhaHash = string.Empty
    });

    return Results.Ok("Usuário criado com sucesso!");
});

app.MapPost("/api/auth/usuarios/cadastro", (UsuarioCadastroRequest request) =>
{
    if (!CineTopRules.IsValidUserRegistration(request))
    {
        return Results.BadRequest("Preencha CPF, nome, email e senha.");
    }

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var existingUsers = connection.Query<(string Cpf, string Email, string SenhaHash)>(@"
        SELECT Cpf, Email, SenhaHash
        FROM Usuarios
        WHERE Cpf = @cpf OR lower(Email) = lower(@email)", new { cpf = request.Cpf, email = request.Email }).ToList();

    var existingCpfUser = existingUsers.FirstOrDefault(user => string.Equals(user.Cpf, request.Cpf, StringComparison.Ordinal));
    var existingEmailUser = existingUsers.FirstOrDefault(user => string.Equals(user.Email, request.Email, StringComparison.OrdinalIgnoreCase));

    if (!string.IsNullOrWhiteSpace(existingCpfUser.Cpf))
    {
        var senhaHashAtual = existingCpfUser.SenhaHash;
        if (!string.IsNullOrWhiteSpace(senhaHashAtual))
        {
            if (!string.IsNullOrWhiteSpace(existingEmailUser.Cpf))
                return Results.BadRequest("Já existe uma conta com este CPF e este e-mail.");

            return Results.BadRequest("Já existe uma conta com este CPF.");
        }

        if (!string.IsNullOrWhiteSpace(existingEmailUser.Cpf) &&
            !string.Equals(existingEmailUser.Cpf, existingCpfUser.Cpf, StringComparison.Ordinal))
        {
            return Results.BadRequest("Já existe uma conta com este e-mail.");
        }

        connection.Execute(@"
            UPDATE Usuarios
            SET Nome = $nome,
                Email = $email,
                SenhaHash = $senhaHash
            WHERE Cpf = $cpf", new
        {
            cpf = request.Cpf,
            nome = request.Nome,
            email = request.Email,
            senhaHash = CineTopRules.HashPassword(request.Senha)
        });

        return Results.Ok(new AuthResponse
        {
            Sucesso = true,
            Perfil = "cliente",
            Nome = request.Nome,
            Cpf = request.Cpf,
            Email = request.Email,
            Mensagem = "Conta atualizada com sucesso."
        });
    }

    if (!string.IsNullOrWhiteSpace(existingEmailUser.Cpf))
        return Results.BadRequest("Já existe uma conta com este e-mail.");

    connection.Execute(@"
        INSERT INTO Usuarios (Cpf, Nome, Email, SenhaHash)
        VALUES ($cpf, $nome, $email, $senhaHash)", new
    {
        cpf = request.Cpf,
        nome = request.Nome,
        email = request.Email,
        senhaHash = CineTopRules.HashPassword(request.Senha)
    });

    return Results.Ok(new AuthResponse
    {
        Sucesso = true,
        Perfil = "cliente",
        Nome = request.Nome,
        Cpf = request.Cpf,
        Email = request.Email,
        Mensagem = "Conta criada com sucesso."
    });
});

app.MapPost("/api/auth/usuarios/login", (UsuarioLoginRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Login) || string.IsNullOrWhiteSpace(request.Senha))
        return Results.BadRequest("Informe seu email ou CPF e a senha.");

    if (CineTopRules.IsAdminCredential(request.Login, request.Senha, adminLogin, adminPassword))
    {
        return Results.Ok(new AuthResponse
        {
            Sucesso = true,
            Perfil = "admin",
            Token = adminToken,
            Nome = "Administrador CineTop",
            Email = "admin@cinetop.com",
            Mensagem = "Acesso administrativo liberado."
        });
    }

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var usuario = connection.QueryFirstOrDefault<(string Cpf, string Nome, string Email, string SenhaHash)>(@"
        SELECT Cpf, Nome, Email, SenhaHash
        FROM Usuarios
        WHERE Cpf = @login OR lower(Email) = lower(@login)", new { login = request.Login });

    if (string.IsNullOrWhiteSpace(usuario.Cpf))
        return Results.BadRequest("Cadastro não encontrado.");

    if (usuario.SenhaHash != CineTopRules.HashPassword(request.Senha))
        return Results.BadRequest("Senha incorreta.");

    return Results.Ok(new AuthResponse
    {
        Sucesso = true,
        Perfil = "cliente",
        Mensagem = "Login realizado com sucesso.",
        Cpf = usuario.Cpf,
        Nome = usuario.Nome,
        Email = usuario.Email
    });
});

app.MapPost("/api/auth/usuarios/redefinir-senha/solicitar", (PasswordResetRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Login))
    {
        return Results.BadRequest(new PasswordResetResponse
        {
            Sucesso = false,
            Mensagem = "Informe o e-mail ou CPF da conta."
        });
    }

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var usuario = connection.QueryFirstOrDefault<(string Cpf, string Email)>(@"
        SELECT Cpf, Email
        FROM Usuarios
        WHERE Cpf = @login OR lower(Email) = lower(@login)", new { login = request.Login });

    if (string.IsNullOrWhiteSpace(usuario.Cpf) || string.IsNullOrWhiteSpace(usuario.Email))
    {
        return Results.Ok(new PasswordResetResponse
        {
            Sucesso = true,
            Mensagem = "Se a conta existir, o código de redefinição será enviado para o e-mail cadastrado."
        });
    }

    var codigo = GeneratePasswordResetCode();
    var codigoHash = HashPasswordResetCode(codigo);
    var expiraEmUtc = DateTime.UtcNow.AddMinutes(10);

    connection.Execute(@"
        INSERT INTO PasswordResetCodes (UsuarioCpf, Email, CodigoHash, ExpiraEmUtc, TentativasInvalidas)
        VALUES (@cpf, @email, @codigoHash, @expiraEmUtc, 0)
        ON CONFLICT(UsuarioCpf) DO UPDATE SET
            Email = excluded.Email,
            CodigoHash = excluded.CodigoHash,
            ExpiraEmUtc = excluded.ExpiraEmUtc,
            TentativasInvalidas = 0", new
    {
        cpf = usuario.Cpf,
        email = usuario.Email,
        codigoHash,
        expiraEmUtc = expiraEmUtc.ToString("O")
    });

    if (canSendPasswordResetEmail)
    {
        try
        {
            SendPasswordResetEmail(
                emailSmtpHost!,
                emailSmtpPort,
                emailSmtpUser!,
                emailSmtpPassword!,
                emailFromAddress!,
                emailFromName,
                emailUseSsl,
                usuario.Email,
                codigo,
                expiraEmUtc);
        }
        catch
        {
            return Results.BadRequest(new PasswordResetResponse
            {
                Sucesso = false,
                Mensagem = "Não foi possível enviar o código por e-mail agora."
            });
        }
    }
    else if (!allowPasswordResetDevCode)
    {
        return Results.BadRequest(new PasswordResetResponse
        {
            Sucesso = false,
            Mensagem = "A redefinição por e-mail não está disponível agora."
        });
    }

    return Results.Ok(new PasswordResetResponse
    {
        Sucesso = true,
        Mensagem = canSendPasswordResetEmail
            ? "Código enviado para o e-mail cadastrado."
            : "Código gerado para ambiente local.",
        EmailDestinoMascarado = MaskEmail(usuario.Email),
        CodigoDesenvolvimento = canSendPasswordResetEmail ? string.Empty : codigo
    });
});

app.MapPost("/api/auth/usuarios/redefinir-senha/confirmar", (PasswordResetConfirmRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Login) ||
        string.IsNullOrWhiteSpace(request.Codigo) ||
        string.IsNullOrWhiteSpace(request.NovaSenha))
    {
        return Results.BadRequest(new PasswordResetResponse
        {
            Sucesso = false,
            Mensagem = "Informe o login, o código e a nova senha."
        });
    }

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var usuario = connection.QueryFirstOrDefault<(string Cpf, string Email)>(@"
        SELECT Cpf, Email
        FROM Usuarios
        WHERE Cpf = @login OR lower(Email) = lower(@login)", new { login = request.Login });

    if (string.IsNullOrWhiteSpace(usuario.Cpf))
    {
        return Results.BadRequest(new PasswordResetResponse
        {
            Sucesso = false,
            Mensagem = "Não encontramos uma conta com esses dados."
        });
    }

    var resetCode = connection.QueryFirstOrDefault<(string CodigoHash, string ExpiraEmUtc, int TentativasInvalidas)>(@"
        SELECT CodigoHash, ExpiraEmUtc, TentativasInvalidas
        FROM PasswordResetCodes
        WHERE UsuarioCpf = @cpf", new { cpf = usuario.Cpf });

    if (string.IsNullOrWhiteSpace(resetCode.CodigoHash))
    {
        return Results.BadRequest(new PasswordResetResponse
        {
            Sucesso = false,
            Mensagem = "Solicite um novo código para redefinir a senha."
        });
    }

    if (!DateTime.TryParse(resetCode.ExpiraEmUtc, null, System.Globalization.DateTimeStyles.RoundtripKind, out var expiraEmUtc) ||
        expiraEmUtc < DateTime.UtcNow)
    {
        connection.Execute("DELETE FROM PasswordResetCodes WHERE UsuarioCpf = @cpf", new { cpf = usuario.Cpf });
        return Results.BadRequest(new PasswordResetResponse
        {
            Sucesso = false,
            Mensagem = "O código expirou. Solicite um novo código."
        });
    }

    if (resetCode.TentativasInvalidas >= 5)
    {
        connection.Execute("DELETE FROM PasswordResetCodes WHERE UsuarioCpf = @cpf", new { cpf = usuario.Cpf });
        return Results.BadRequest(new PasswordResetResponse
        {
            Sucesso = false,
            Mensagem = "Muitas tentativas inválidas. Solicite um novo código."
        });
    }

    if (!string.Equals(resetCode.CodigoHash, HashPasswordResetCode(request.Codigo), StringComparison.Ordinal))
    {
        connection.Execute(@"
            UPDATE PasswordResetCodes
            SET TentativasInvalidas = TentativasInvalidas + 1
            WHERE UsuarioCpf = @cpf", new { cpf = usuario.Cpf });

        return Results.BadRequest(new PasswordResetResponse
        {
            Sucesso = false,
            Mensagem = "Código inválido. Confira o e-mail e tente novamente."
        });
    }

    connection.Execute(@"
        UPDATE Usuarios
        SET SenhaHash = @senhaHash
        WHERE Cpf = @cpf", new
    {
        cpf = usuario.Cpf,
        senhaHash = CineTopRules.HashPassword(request.NovaSenha)
    });

    connection.Execute("DELETE FROM PasswordResetCodes WHERE UsuarioCpf = @cpf", new { cpf = usuario.Cpf });

    return Results.Ok(new PasswordResetResponse
    {
        Sucesso = true,
        Mensagem = "Senha redefinida com sucesso."
    });
});

app.MapPost("/api/auth/admin/login", (AdminLoginRequest request) =>
{
    if (!CineTopRules.IsAdminCredential(request.Login, request.Senha, adminLogin, adminPassword))
        return Results.BadRequest("Login de administrador invalido.");

    return Results.Ok(new AuthResponse
    {
        Sucesso = true,
        Perfil = "admin",
        Token = adminToken,
        Nome = "Administrador CineTop",
        Mensagem = "Acesso administrativo liberado."
    });
});

app.MapGet("/api/usuarios", () =>
{
    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var usuarios = connection.Query<Usuario>("SELECT Cpf, Nome, Email FROM Usuarios").ToList();

    return Results.Ok(usuarios);
});

app.MapGet("/api/usuarios/{cpf}/perfil", (string cpf) =>
{
    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var perfil = connection.QueryFirstOrDefault<UsuarioPerfil>(@"
        SELECT
            Cpf,
            Nome,
            Sobrenome,
            Email,
            PaisResidencia,
            TipoDocumento,
            CodigoPais,
            Telefone,
            DataNascimento,
            Sexo
        FROM Usuarios
        WHERE Cpf = @cpf", new { cpf });

    return perfil is null
        ? Results.NotFound("Usuário não encontrado.")
        : Results.Ok(perfil);
});

app.MapPut("/api/usuarios/{cpf}/perfil", (string cpf, UsuarioPerfil perfil) =>
{
    if (string.IsNullOrWhiteSpace(perfil.Nome) ||
        string.IsNullOrWhiteSpace(perfil.Email))
    {
        return Results.BadRequest("Preencha pelo menos nome e email para atualizar o perfil.");
    }

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var updated = connection.Execute(@"
        UPDATE Usuarios
        SET Nome = @nome,
            Sobrenome = @sobrenome,
            Email = @email,
            PaisResidencia = @paisResidencia,
            TipoDocumento = @tipoDocumento,
            CodigoPais = @codigoPais,
            Telefone = @telefone,
            DataNascimento = @dataNascimento,
            Sexo = @sexo
        WHERE Cpf = @cpf", new
    {
        cpf,
        nome = perfil.Nome,
        sobrenome = perfil.Sobrenome,
        email = perfil.Email,
        paisResidencia = string.IsNullOrWhiteSpace(perfil.PaisResidencia) ? "Brasil" : perfil.PaisResidencia,
        tipoDocumento = string.IsNullOrWhiteSpace(perfil.TipoDocumento) ? "CPF" : perfil.TipoDocumento,
        codigoPais = string.IsNullOrWhiteSpace(perfil.CodigoPais) ? "+55" : perfil.CodigoPais,
        telefone = perfil.Telefone ?? string.Empty,
        dataNascimento = perfil.DataNascimento?.ToString("yyyy-MM-dd"),
        sexo = perfil.Sexo ?? string.Empty
    });

    if (updated == 0)
        return Results.NotFound("Usuário não encontrado.");

    var perfilAtualizado = connection.QueryFirst<UsuarioPerfil>(@"
        SELECT
            Cpf,
            Nome,
            Sobrenome,
            Email,
            PaisResidencia,
            TipoDocumento,
            CodigoPais,
            Telefone,
            DataNascimento,
            Sexo
        FROM Usuarios
        WHERE Cpf = @cpf", new { cpf });

    return Results.Ok(perfilAtualizado);
});

app.MapPost("/api/eventos", (Filme filme, HttpContext httpContext) =>
{
    return CreateFilme(filme, httpContext);
});

app.MapPost("/api/filmes", (Filme filme, HttpContext httpContext) =>
{
    return CreateFilme(filme, httpContext);
});

app.MapGet("/api/admin/eventos", (HttpContext httpContext) =>
{
    return GetAdminFilmes(httpContext);
});

app.MapGet("/api/admin/filmes", (HttpContext httpContext) =>
{
    return GetAdminFilmes(httpContext);
});

app.MapPut("/api/admin/eventos/{id:int}", (int id, FilmeAdminRequest filme, HttpContext httpContext) =>
{
    return UpdateFilme(id, filme, httpContext);
});

app.MapPut("/api/admin/filmes/{id:int}", (int id, FilmeAdminRequest filme, HttpContext httpContext) =>
{
    return UpdateFilme(id, filme, httpContext);
});

app.MapDelete("/api/admin/eventos/{id:int}", (int id, HttpContext httpContext) =>
{
    return DeleteFilme(id, httpContext);
});

app.MapDelete("/api/admin/filmes/{id:int}", (int id, HttpContext httpContext) =>
{
    return DeleteFilme(id, httpContext);
});

app.MapGet("/api/admin/vendas", (HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var vendas = connection.Query<AdminVendaResumoResponse>(@"
        SELECT
            r.Id,
            'CT-' || printf('%06d', r.Id) AS CodigoPedido,
            u.Nome AS ClienteNome,
            u.Email AS ClienteEmail,
            u.Cpf AS ClienteCpf,
            e.Nome AS FilmeNome,
            e.DataEvento AS DataSessao,
            e.LocalEvento AS Sala,
            e.CidadeEvento AS Cidade,
            r.DataReserva AS DataCompra,
            COALESCE(NULLIF(r.FormaPagamento, ''), 'Não informado') AS FormaPagamento,
            r.ValorFinalPago AS ValorPago,
            r.Quantidade,
            COALESCE(NULLIF(r.StatusPagamento, ''), 'Pago') AS StatusPagamento,
            r.Assentos,
            COALESCE(NULLIF(r.StatusIngresso, ''), 'Válido') AS StatusIngresso,
            COALESCE(r.CupomUtilizado, '') AS CupomUtilizado
        FROM Reservas r
        INNER JOIN Usuarios u ON u.Cpf = r.UsuarioCpf
        INNER JOIN Eventos e ON e.Id = r.EventoId
        ORDER BY r.DataReserva DESC, r.Id DESC").ToList();

    return Results.Ok(vendas);
});

app.MapGet("/api/eventos", () =>
{
    return GetFilmes();
});

app.MapGet("/api/filmes", () =>
{
    return GetFilmes();
});

app.MapGet("/api/eventos/{id:int}", (int id) =>
{
    return GetFilmeById(id);
});

app.MapGet("/api/filmes/{id:int}", (int id) =>
{
    return GetFilmeById(id);
});

app.MapGet("/api/eventos/{id:int}/assentos-ocupados", (int id) =>
{
    return GetAssentosOcupados(id);
});

app.MapGet("/api/filmes/{id:int}/assentos-ocupados", (int id) =>
{
    return GetAssentosOcupados(id);
});

IResult CreateFilme(Filme filme, HttpContext httpContext)
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    if (!CineTopRules.IsValidEvent(filme))
        return Results.BadRequest("Preencha os dados do filme corretamente.");

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    connection.Execute(@"
        INSERT INTO Eventos (Nome, LocalEvento, CidadeEvento, Artista, GeneroMusical, CapacidadeTotal, DataEvento, PrecoPadrao, DuracaoMinutos, Classificacao, Sinopse, ImagemUrl)
        VALUES (@nome, @sala, @cidade, @diretor, @genero, @capacidade, @data, @preco, @duracao, @classificacao, @sinopse, @imagem)", new
    {
        nome = filme.Nome,
        sala = filme.Sala,
        cidade = filme.Cidade,
        diretor = filme.Diretor,
        genero = filme.Genero,
        capacidade = filme.CapacidadeTotal,
        data = filme.DataSessao.ToString("s"),
        preco = filme.PrecoPadrao,
        duracao = filme.DuracaoMinutos,
        classificacao = filme.Classificacao,
        sinopse = filme.Sinopse,
        imagem = string.IsNullOrWhiteSpace(filme.ImagemUrl) ? null : filme.ImagemUrl
    });

    return Results.Ok("Filme criado com sucesso!");
}

IResult GetAdminFilmes(HttpContext httpContext)
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var filmes = connection.Query<Filme>($"{filmesSelectSql} ORDER BY DataEvento").ToList();

    return Results.Ok(filmes);
}

IResult UpdateFilme(int id, FilmeAdminRequest filme, HttpContext httpContext)
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    if (!CineTopRules.IsValidEvent(new Filme
    {
        Nome = filme.Nome,
        Sala = filme.Sala,
        Cidade = filme.Cidade,
        Diretor = filme.Diretor,
        Genero = filme.Genero,
        CapacidadeTotal = filme.CapacidadeTotal,
        DataSessao = filme.DataSessao,
        PrecoPadrao = filme.PrecoPadrao,
        DuracaoMinutos = filme.DuracaoMinutos,
        Classificacao = filme.Classificacao,
        Sinopse = filme.Sinopse,
        ImagemUrl = filme.ImagemUrl
    }))
        return Results.BadRequest("Preencha os dados do filme corretamente.");

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var updated = connection.Execute(@"
        UPDATE Eventos
        SET Nome = $nome,
            LocalEvento = $sala,
            CidadeEvento = $cidade,
            Artista = $diretor,
            GeneroMusical = $genero,
            CapacidadeTotal = $capacidade,
            DataEvento = $data,
            PrecoPadrao = $preco,
            DuracaoMinutos = $duracao,
            Classificacao = $classificacao,
            Sinopse = $sinopse,
            ImagemUrl = $imagem
        WHERE Id = $id", new
    {
        id,
        nome = filme.Nome,
        sala = filme.Sala,
        cidade = filme.Cidade,
        diretor = filme.Diretor,
        genero = filme.Genero,
        capacidade = filme.CapacidadeTotal,
        data = filme.DataSessao.ToString("s"),
        preco = filme.PrecoPadrao,
        duracao = filme.DuracaoMinutos,
        classificacao = filme.Classificacao,
        sinopse = filme.Sinopse,
        imagem = string.IsNullOrWhiteSpace(filme.ImagemUrl) ? null : filme.ImagemUrl
    });
    if (updated == 0)
        return Results.NotFound("Filme não encontrado.");

    return Results.Ok("Filme atualizado com sucesso!");
}

IResult DeleteFilme(int id, HttpContext httpContext)
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    using var connection = new SqliteConnection(connectionString);
    connection.Open();
    using var transaction = connection.BeginTransaction();

    connection.Execute(
        "DELETE FROM Reservas WHERE EventoId = @id",
        new { id },
        transaction);

    var deleted = connection.Execute(
        "DELETE FROM Eventos WHERE Id = @id",
        new { id },
        transaction);
    if (deleted == 0)
        return Results.NotFound("Filme não encontrado.");

    transaction.Commit();

    return Results.Ok("Filme removido com sucesso!");
}

IResult GetFilmes()
{
    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var filmes = connection.Query<Filme>(filmesSelectSql).ToList();

    return Results.Ok(filmes);
}

IResult GetFilmeById(int id)
{
    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var filme = connection.QueryFirstOrDefault<Filme>(
        $"{filmesSelectSql} WHERE Id = @id",
        new { id });

    return filme is null ? Results.NotFound("Filme não encontrado.") : Results.Ok(filme);
}

IResult GetAssentosOcupados(int id)
{
    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var eventoExiste = connection.ExecuteScalar<int>(
        "SELECT COUNT(*) FROM Eventos WHERE Id = @id",
        new { id });

    if (eventoExiste == 0)
        return Results.NotFound("Filme não encontrado.");

    var assentos = connection.Query<string>(
        "SELECT Assentos FROM Reservas WHERE EventoId = @id AND Assentos <> ''",
        new { id })
        .SelectMany(value => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .OrderBy(value => value)
        .ToList();

    return Results.Ok(new
    {
        EventoId = id,
        AssentosOcupados = assentos
    });
}

app.MapGet("/api/admin/cupons", (HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var cupons = connection.Query<Cupom>(
        "SELECT Codigo, PorcentagemDesconto, ValorMinimoRegra FROM Cupons ORDER BY Codigo")
        .ToList();

    return Results.Ok(cupons);
});

app.MapGet("/api/admin/generos", (HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var generos = connection.Query<GeneroCatalogo>(
        "SELECT Nome FROM GenerosCatalogo ORDER BY Nome")
        .ToList();

    return Results.Ok(generos);
});

app.MapPost("/api/admin/generos", (GeneroCatalogo genero, HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    if (string.IsNullOrWhiteSpace(genero.Nome))
        return Results.BadRequest("Informe o nome do gênero.");

    var nomeNormalizado = genero.Nome.Trim();

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    if (connection.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM GenerosCatalogo WHERE lower(Nome) = lower(@nome)",
            new { nome = nomeNormalizado }) > 0)
    {
        return Results.BadRequest("Esse gênero já está cadastrado.");
    }

    connection.Execute(
        "INSERT INTO GenerosCatalogo (Nome) VALUES (@nome)",
        new { nome = nomeNormalizado });

    return Results.Ok("Gênero criado com sucesso.");
});

app.MapPut("/api/admin/generos/{nome}", (string nome, GeneroCatalogo genero, HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    var nomeAtual = nome.Trim();
    var novoNome = genero.Nome.Trim();

    if (string.IsNullOrWhiteSpace(nomeAtual) || string.IsNullOrWhiteSpace(novoNome))
        return Results.BadRequest("Informe um nome válido para o gênero.");

    using var connection = new SqliteConnection(connectionString);
    connection.Open();
    using var transaction = connection.BeginTransaction();

    var existe = connection.ExecuteScalar<int>(
        "SELECT COUNT(*) FROM GenerosCatalogo WHERE lower(Nome) = lower(@nome)",
        new { nome = nomeAtual }, transaction);

    if (existe == 0)
        return Results.NotFound("Gênero não encontrado.");

    var duplicado = connection.ExecuteScalar<int>(
        "SELECT COUNT(*) FROM GenerosCatalogo WHERE lower(Nome) = lower(@nome) AND lower(Nome) <> lower(@atual)",
        new { nome = novoNome, atual = nomeAtual }, transaction);

    if (duplicado > 0)
        return Results.BadRequest("Já existe outro gênero com esse nome.");

    connection.Execute(
        "UPDATE GenerosCatalogo SET Nome = @novoNome WHERE lower(Nome) = lower(@nomeAtual)",
        new { novoNome, nomeAtual = nomeAtual }, transaction);

    connection.Execute(
        "UPDATE Eventos SET GeneroMusical = @novoNome WHERE lower(GeneroMusical) = lower(@nomeAtual)",
        new { novoNome, nomeAtual = nomeAtual }, transaction);

    transaction.Commit();
    return Results.Ok("Gênero atualizado com sucesso.");
});

app.MapDelete("/api/admin/generos/{nome}", (string nome, HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    var nomeAtual = nome.Trim();
    if (string.IsNullOrWhiteSpace(nomeAtual))
        return Results.BadRequest("Informe um gênero válido.");

    using var connection = new SqliteConnection(connectionString);
    connection.Open();
    using var transaction = connection.BeginTransaction();

    var emUso = connection.ExecuteScalar<int>(
        "SELECT COUNT(*) FROM Eventos WHERE lower(GeneroMusical) = lower(@nome)",
        new { nome = nomeAtual }, transaction);

    if (emUso > 0)
        return Results.BadRequest("Não é possível excluir um gênero que já está em uso por filmes cadastrados.");

    var removido = connection.Execute(
        "DELETE FROM GenerosCatalogo WHERE lower(Nome) = lower(@nome)",
        new { nome = nomeAtual }, transaction);

    if (removido == 0)
        return Results.NotFound("Gênero não encontrado.");

    transaction.Commit();
    return Results.Ok("Gênero removido com sucesso.");
});

app.MapGet("/api/admin/cidades", (HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var cidades = connection.Query<CidadeCatalogo>(
        "SELECT Nome FROM CidadesCatalogo ORDER BY Nome")
        .ToList();

    return Results.Ok(cidades);
});

app.MapPost("/api/admin/cidades", (CidadeCatalogo cidade, HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    if (string.IsNullOrWhiteSpace(cidade.Nome))
        return Results.BadRequest("Informe o nome da cidade.");

    var nomeNormalizado = cidade.Nome.Trim();

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    if (connection.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM CidadesCatalogo WHERE lower(Nome) = lower(@nome)",
            new { nome = nomeNormalizado }) > 0)
    {
        return Results.BadRequest("Essa cidade já está cadastrada.");
    }

    connection.Execute(
        "INSERT INTO CidadesCatalogo (Nome) VALUES (@nome)",
        new { nome = nomeNormalizado });

    return Results.Ok("Cidade criada com sucesso.");
});

app.MapPut("/api/admin/cidades/{nome}", (string nome, CidadeCatalogo cidade, HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    var nomeAtual = nome.Trim();
    var novoNome = cidade.Nome.Trim();

    if (string.IsNullOrWhiteSpace(nomeAtual) || string.IsNullOrWhiteSpace(novoNome))
        return Results.BadRequest("Informe um nome válido para a cidade.");

    using var connection = new SqliteConnection(connectionString);
    connection.Open();
    using var transaction = connection.BeginTransaction();

    var existe = connection.ExecuteScalar<int>(
        "SELECT COUNT(*) FROM CidadesCatalogo WHERE lower(Nome) = lower(@nome)",
        new { nome = nomeAtual }, transaction);

    if (existe == 0)
        return Results.NotFound("Cidade não encontrada.");

    var duplicado = connection.ExecuteScalar<int>(
        "SELECT COUNT(*) FROM CidadesCatalogo WHERE lower(Nome) = lower(@nome) AND lower(Nome) <> lower(@atual)",
        new { nome = novoNome, atual = nomeAtual }, transaction);

    if (duplicado > 0)
        return Results.BadRequest("Já existe outra cidade com esse nome.");

    connection.Execute(
        "UPDATE CidadesCatalogo SET Nome = @novoNome WHERE lower(Nome) = lower(@nomeAtual)",
        new { novoNome, nomeAtual = nomeAtual }, transaction);

    connection.Execute(
        "UPDATE Eventos SET CidadeEvento = @novoNome WHERE lower(CidadeEvento) = lower(@nomeAtual)",
        new { novoNome, nomeAtual = nomeAtual }, transaction);

    transaction.Commit();
    return Results.Ok("Cidade atualizada com sucesso.");
});

app.MapDelete("/api/admin/cidades/{nome}", (string nome, HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    var nomeAtual = nome.Trim();
    if (string.IsNullOrWhiteSpace(nomeAtual))
        return Results.BadRequest("Informe uma cidade válida.");

    using var connection = new SqliteConnection(connectionString);
    connection.Open();
    using var transaction = connection.BeginTransaction();

    var emUso = connection.ExecuteScalar<int>(
        "SELECT COUNT(*) FROM Eventos WHERE lower(CidadeEvento) = lower(@nome)",
        new { nome = nomeAtual }, transaction);

    if (emUso > 0)
        return Results.BadRequest("Não é possível excluir uma cidade que já está em uso por filmes cadastrados.");

    var removido = connection.Execute(
        "DELETE FROM CidadesCatalogo WHERE lower(Nome) = lower(@nome)",
        new { nome = nomeAtual }, transaction);

    if (removido == 0)
        return Results.NotFound("Cidade não encontrada.");

    transaction.Commit();
    return Results.Ok("Cidade removida com sucesso.");
});

app.MapPost("/api/cupons", (Cupom cupom, HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    if (!CineTopRules.IsValidCoupon(cupom))
        return Results.BadRequest("Preencha os dados do cupom corretamente.");

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    if (connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Cupons WHERE Codigo = @codigo", new { codigo = cupom.Codigo }) > 0)
        return Results.BadRequest("Cupom já existe.");

    connection.Execute(@"
        INSERT INTO Cupons (Codigo, PorcentagemDesconto, ValorMinimoRegra)
        VALUES (@codigo, @desconto, @valorMinimo)", new
    {
        codigo = cupom.Codigo,
        desconto = cupom.PorcentagemDesconto,
        valorMinimo = cupom.ValorMinimoRegra
    });

    return Results.Ok("Cupom criado com sucesso!");
});

app.MapPut("/api/admin/cupons/{codigo}", (string codigo, Cupom cupom, HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    if (!CineTopRules.IsValidCoupon(cupom))
        return Results.BadRequest("Preencha os dados do cupom corretamente.");

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var updated = connection.Execute(@"
        UPDATE Cupons
        SET PorcentagemDesconto = @desconto,
            ValorMinimoRegra = @valorMinimo
        WHERE Codigo = @codigo", new
    {
        codigo,
        desconto = cupom.PorcentagemDesconto,
        valorMinimo = cupom.ValorMinimoRegra
    });

    if (updated == 0)
        return Results.NotFound("Cupom não encontrado.");

    return Results.Ok("Cupom atualizado com sucesso!");
});

app.MapDelete("/api/admin/cupons/{codigo}", (string codigo, HttpContext httpContext) =>
{
    var adminResult = EnsureAdminAccess(httpContext);
    if (adminResult is not null)
        return adminResult;

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var deleted = connection.Execute("DELETE FROM Cupons WHERE Codigo = @codigo", new { codigo });

    if (deleted == 0)
        return Results.NotFound("Cupom não encontrado.");

    return Results.Ok("Cupom removido com sucesso!");
});

app.MapPost("/api/cupons/preview", (ReservaCheckoutRequest request) =>
{
    if (!CineTopRules.IsValidCheckout(request))
        return Results.BadRequest(new ReservaCheckoutResponse
        {
            Sucesso = false,
            Mensagem = "Informe o CPF do usuário e pelo menos um ingresso válido."
        });

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var usuarioExiste = connection.ExecuteScalar<int>(
        "SELECT COUNT(*) FROM Usuarios WHERE Cpf = @cpf",
        new { cpf = request.UsuarioCpf });

    if (usuarioExiste == 0)
        return Results.BadRequest(new ReservaCheckoutResponse
        {
            Sucesso = false,
            Mensagem = "Usuário não encontrado para calcular o desconto."
        });

    var eventoIds = request.Itens.Select(item => item.EventoId).Distinct().ToArray();
    var filmes = connection.Query<Filme>(
        $"{filmesSelectSql} WHERE Id IN @ids",
        new { ids = eventoIds }).ToList();

    if (filmes.Count != eventoIds.Length)
        return Results.BadRequest(new ReservaCheckoutResponse
        {
            Sucesso = false,
            Mensagem = "Um ou mais filmes não foram encontrados."
        });

    Cupom? cupom = null;
    if (!string.IsNullOrWhiteSpace(request.CupomCodigo))
    {
        cupom = connection.QueryFirstOrDefault<Cupom>(
            "SELECT Codigo, PorcentagemDesconto, ValorMinimoRegra FROM Cupons WHERE lower(Codigo) = lower(@codigo)",
            new { codigo = request.CupomCodigo });

        if (cupom is null)
            return Results.BadRequest(new ReservaCheckoutResponse
            {
                Sucesso = false,
                Mensagem = "Cupom não encontrado."
            });
    }

    decimal totalOriginal = 0;
    decimal totalComDesconto = 0;

    foreach (var item in request.Itens)
    {
        var filme = filmes.First(current => current.Id == item.EventoId);
        var subtotal = filme.PrecoPadrao * item.Quantidade;
        var subtotalComDesconto = subtotal;

        if (cupom is not null && filme.PrecoPadrao >= cupom.ValorMinimoRegra)
            subtotalComDesconto = subtotal - (subtotal * (cupom.PorcentagemDesconto / 100m));

        totalOriginal += subtotal;
        totalComDesconto += subtotalComDesconto;
    }

    return Results.Ok(new ReservaCheckoutResponse
    {
        Sucesso = true,
        Mensagem = cupom is null
            ? "Resumo calculado sem cupom."
            : totalOriginal == totalComDesconto
                ? "Cupom válido, mas sem desconto para os itens atuais."
                : "Cupom aplicado com sucesso.",
        CupomAplicado = cupom?.Codigo ?? string.Empty,
        TotalOriginal = decimal.Round(totalOriginal, 2),
        DescontoAplicado = decimal.Round(totalOriginal - totalComDesconto, 2),
        TotalFinal = decimal.Round(totalComDesconto, 2)
    });
});

app.MapPost("/api/reservas", (ReservaCheckoutRequest request) =>
{
    try
    {
    if (!CineTopRules.IsValidCheckout(request))
        return Results.BadRequest(new ReservaCheckoutResponse
        {
            Sucesso = false,
            Mensagem = "Informe o CPF do usuário e pelo menos um ingresso válido."
        });

    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var usuarioExiste = connection.ExecuteScalar<int>(
        "SELECT COUNT(*) FROM Usuarios WHERE Cpf = @cpf",
        new { cpf = request.UsuarioCpf });

    if (usuarioExiste == 0)
        return Results.BadRequest(new ReservaCheckoutResponse
        {
            Sucesso = false,
            Mensagem = "Usuário não encontrado para concluir a compra."
        });

    var eventoIds = request.Itens.Select(item => item.EventoId).Distinct().ToArray();
    var filmes = connection.Query<Filme>(
        $"{filmesSelectSql} WHERE Id IN @ids",
        new { ids = eventoIds }).ToList();

    if (filmes.Count != eventoIds.Length)
        return Results.BadRequest(new ReservaCheckoutResponse
        {
            Sucesso = false,
            Mensagem = "Um ou mais filmes não foram encontrados."
        });

    foreach (var item in request.Itens)
    {
        var filme = filmes.First(current => current.Id == item.EventoId);
        var assentosOcupados = connection.Query<string>(
            "SELECT Assentos FROM Reservas WHERE EventoId = @eventoId AND Assentos <> ''",
            new { eventoId = item.EventoId })
            .SelectMany(value => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var assentosDuplicados = item.Assentos
            .GroupBy(value => value, StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (assentosDuplicados)
            return Results.BadRequest(new ReservaCheckoutResponse
            {
                Sucesso = false,
                Mensagem = $"Selecione assentos únicos para o filme {filme.Nome}."
            });

        var assentoJaReservado = item.Assentos.FirstOrDefault(assento => assentosOcupados.Contains(assento));
        if (!string.IsNullOrWhiteSpace(assentoJaReservado))
            return Results.BadRequest(new ReservaCheckoutResponse
            {
                Sucesso = false,
                Mensagem = $"O assento {assentoJaReservado} do filme {filme.Nome} já foi reservado."
            });

        var reservasMesmoCpfNoEvento = connection.ExecuteScalar<int>(
            "SELECT COALESCE(SUM(Quantidade), 0) FROM Reservas WHERE UsuarioCpf = @cpf AND EventoId = @eventoId",
            new { cpf = request.UsuarioCpf, eventoId = item.EventoId });

        if (reservasMesmoCpfNoEvento + item.Quantidade > 7)
            return Results.BadRequest(new ReservaCheckoutResponse
            {
                Sucesso = false,
                Mensagem = $"O CPF informado não pode ter mais de 7 ingressos para o filme {filme.Nome}."
            });

        var ingressosReservados = connection.ExecuteScalar<int>(
            "SELECT COALESCE(SUM(Quantidade), 0) FROM Reservas WHERE EventoId = @eventoId",
            new { eventoId = item.EventoId });

        if (ingressosReservados + item.Quantidade > filme.CapacidadeTotal)
            return Results.BadRequest(new ReservaCheckoutResponse
            {
                Sucesso = false,
                Mensagem = $"O filme {filme.Nome} não possui mais lugares suficientes."
            });
    }

    Cupom? cupom = null;
    if (!string.IsNullOrWhiteSpace(request.CupomCodigo))
    {
        cupom = connection.QueryFirstOrDefault<Cupom>(
            "SELECT Codigo, PorcentagemDesconto, ValorMinimoRegra FROM Cupons WHERE lower(Codigo) = lower(@codigo)",
            new { codigo = request.CupomCodigo });

        if (cupom is null)
            return Results.BadRequest(new ReservaCheckoutResponse
            {
                Sucesso = false,
                Mensagem = "Cupom não encontrado."
            });
    }

    decimal totalOriginal = 0;
    decimal totalComDesconto = 0;
    var reservasParaInserir = new List<Reserva>();

    foreach (var item in request.Itens)
    {
        var filme = filmes.First(current => current.Id == item.EventoId);
        var subtotal = filme.PrecoPadrao * item.Quantidade;
        var subtotalComDesconto = subtotal;

        if (cupom is not null && filme.PrecoPadrao >= cupom.ValorMinimoRegra)
        {
            subtotalComDesconto = subtotal - (subtotal * (cupom.PorcentagemDesconto / 100m));
        }

        totalOriginal += subtotal;
        totalComDesconto += subtotalComDesconto;

        reservasParaInserir.Add(new Reserva
        {
            UsuarioCpf = request.UsuarioCpf,
            EventoId = item.EventoId,
            CupomUtilizado = cupom?.Codigo ?? string.Empty,
            Assentos = string.Join(", ", item.Assentos.OrderBy(value => value)),
            Quantidade = item.Quantidade,
            PrecoUnitario = filme.PrecoPadrao,
            ValorFinalPago = decimal.Round(subtotalComDesconto, 2),
            DataReserva = DateTime.UtcNow,
            FormaPagamento = NormalizePaymentMethod(request.FormaPagamento),
            StatusPagamento = "Pago",
            StatusIngresso = "Válido"
        });
    }

    using var transaction = connection.BeginTransaction();

    foreach (var reserva in reservasParaInserir)
    {
        connection.Execute(@"
            INSERT INTO Reservas (UsuarioCpf, EventoId, CupomUtilizado, Assentos, Quantidade, PrecoUnitario, ValorFinalPago, DataReserva, FormaPagamento, StatusPagamento, StatusIngresso)
            VALUES (@UsuarioCpf, @EventoId, @CupomUtilizado, @Assentos, @Quantidade, @PrecoUnitario, @ValorFinalPago, @DataReserva, @FormaPagamento, @StatusPagamento, @StatusIngresso)",
            new
            {
                reserva.UsuarioCpf,
                reserva.EventoId,
                reserva.CupomUtilizado,
                reserva.Assentos,
                reserva.Quantidade,
                reserva.PrecoUnitario,
                reserva.ValorFinalPago,
                DataReserva = reserva.DataReserva.ToString("s"),
                reserva.FormaPagamento,
                reserva.StatusPagamento,
                reserva.StatusIngresso
            }, transaction);
    }

    transaction.Commit();

    return Results.Ok(new ReservaCheckoutResponse
    {
        Sucesso = true,
        Mensagem = "Compra concluída com sucesso.",
        CupomAplicado = cupom?.Codigo ?? string.Empty,
        TotalOriginal = decimal.Round(totalOriginal, 2),
        DescontoAplicado = decimal.Round(totalOriginal - totalComDesconto, 2),
        TotalFinal = decimal.Round(totalComDesconto, 2)
    });
    }
    catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
    {
        return Results.BadRequest(new ReservaCheckoutResponse
        {
            Sucesso = false,
            Mensagem = "Não foi possível concluir a compra com os dados atuais. Revise o cupom e os assentos selecionados."
        });
    }
    catch
    {
        return Results.BadRequest(new ReservaCheckoutResponse
        {
            Sucesso = false,
            Mensagem = "Não foi possível concluir a compra agora. Tente novamente em instantes."
        });
    }
});

app.MapGet("/api/reservas/{cpf}", (string cpf) =>
{
    using var connection = new SqliteConnection(connectionString);
    connection.Open();

    var reservas = connection.Query<ReservaResumoResponse>(@"
        SELECT
            r.Id,
            r.UsuarioCpf,
            r.EventoId,
            e.Nome AS EventoNome,
            COALESCE(r.CupomUtilizado, '') AS CupomUtilizado,
            r.Assentos,
            r.Quantidade,
            r.PrecoUnitario,
            r.ValorFinalPago,
            r.DataReserva
        FROM Reservas r
        INNER JOIN Eventos e ON e.Id = r.EventoId
        WHERE r.UsuarioCpf = @cpf
        ORDER BY r.DataReserva DESC", new { cpf }).ToList();

    return Results.Ok(reservas);
});

app.Run();

IResult? EnsureAdminAccess(HttpContext httpContext)
{
    if (!httpContext.Request.Headers.TryGetValue("X-Admin-Token", out var token) || token != adminToken)
        return Results.Unauthorized();

    return null;
}

static void EnsureDefaultGenres(SqliteConnection connection, IEnumerable<string> defaultGenres)
{
    foreach (var genero in defaultGenres
        .Concat(connection.Query<string>("SELECT DISTINCT GeneroMusical FROM Eventos WHERE GeneroMusical <> ''"))
        .Where(genero => !string.IsNullOrWhiteSpace(genero))
        .Select(genero => genero.Trim())
        .Distinct(StringComparer.OrdinalIgnoreCase))
    {
        connection.Execute(
            "INSERT OR IGNORE INTO GenerosCatalogo (Nome) VALUES (@nome)",
            new { nome = genero });
    }
}

static void EnsureDefaultCities(SqliteConnection connection, IEnumerable<string> defaultCities)
{
    foreach (var cidade in defaultCities
        .Concat(connection.Query<string>("SELECT DISTINCT CidadeEvento FROM Eventos WHERE CidadeEvento <> ''"))
        .Where(cidade => !string.IsNullOrWhiteSpace(cidade))
        .Select(cidade => cidade.Trim())
        .Distinct(StringComparer.OrdinalIgnoreCase))
    {
        connection.Execute(
            "INSERT OR IGNORE INTO CidadesCatalogo (Nome) VALUES (@nome)",
            new { nome = cidade });
    }
}

static void EnsureColumnExists(SqliteConnection connection, string tableName, string columnName, string sqlDefinition)
{
    var pragmaCmd = connection.CreateCommand();
    pragmaCmd.CommandText = $"PRAGMA table_info({tableName})";

    using var reader = pragmaCmd.ExecuteReader();
    while (reader.Read())
    {
        if (string.Equals(reader.GetString(1), columnName, StringComparison.OrdinalIgnoreCase))
            return;
    }

    var alterCmd = connection.CreateCommand();
    alterCmd.CommandText = $"ALTER TABLE {tableName} ADD COLUMN {columnName} {sqlDefinition}";
    alterCmd.ExecuteNonQuery();
}

static void EnsureDemoFilmes(SqliteConnection connection)
{
    var demoEvents = new[]
    {
        new Filme
        {
            Nome = "Horizonte Final",
            Sala = "Sala 5 - Prime",
            Cidade = "São Paulo",
            Diretor = "Ana Martins",
            Genero = "Drama",
            CapacidadeTotal = 180,
            DataSessao = new DateTime(2026, 6, 20, 17, 0, 0),
            PrecoPadrao = 39.90m,
            DuracaoMinutos = 128,
            Classificacao = "14 anos",
            Sinopse = "Um drama sobre escolhas, tempo e reconciliação.",
            ImagemUrl = "https://images.unsplash.com/photo-1517604931442-7e0c8ed2963c?auto=format&fit=crop&w=1200&q=80"
        },
        new Filme
        {
            Nome = "Cidade em Chamas",
            Sala = "Sala 2",
            Cidade = "Rio de Janeiro",
            Diretor = "Bruno Tavares",
            Genero = "Ação",
            CapacidadeTotal = 220,
            DataSessao = new DateTime(2026, 7, 12, 21, 0, 0),
            PrecoPadrao = 34.90m,
            DuracaoMinutos = 118,
            Classificacao = "16 anos",
            Sinopse = "Uma operação policial vira uma corrida contra o tempo no centro da cidade.",
            ImagemUrl = "https://images.unsplash.com/photo-1489599849927-2ee91cede3ba?auto=format&fit=crop&w=1200&q=80"
        },
        new Filme
        {
            Nome = "Planeta Lume",
            Sala = "Sala 7 XD",
            Cidade = "São Paulo",
            Diretor = "Carla Nogueira",
            Genero = "Ficção Científica",
            CapacidadeTotal = 210,
            DataSessao = new DateTime(2026, 8, 8, 20, 30, 0),
            PrecoPadrao = 41.90m,
            DuracaoMinutos = 136,
            Classificacao = "12 anos",
            Sinopse = "Uma tripulacao precisa decidir entre salvar a Terra ou descobrir um novo lar.",
            ImagemUrl = "https://images.unsplash.com/photo-1440404653325-ab127d49abc1?auto=format&fit=crop&w=1200&q=80"
        },
        new Filme
        {
            Nome = "Bosque das Estrelas",
            Sala = "Sala 1",
            Cidade = "Rio de Janeiro",
            Diretor = "Renata Alves",
            Genero = "Animação",
            CapacidadeTotal = 200,
            DataSessao = new DateTime(2026, 9, 5, 19, 30, 0),
            PrecoPadrao = 29.90m,
            DuracaoMinutos = 104,
            Classificacao = "Livre",
            Sinopse = "Criaturas mágicas unem forças para salvar um bosque que perdeu o brilho.",
            ImagemUrl = "https://images.unsplash.com/photo-1536440136628-849c177e76a1?auto=format&fit=crop&w=1200&q=80"
        },
        new Filme
        {
            Nome = "Vento Norte",
            Sala = "Sala 4",
            Cidade = "Belo Horizonte",
            Diretor = "Diego Campos",
            Genero = "Suspense",
            CapacidadeTotal = 170,
            DataSessao = new DateTime(2026, 10, 17, 22, 0, 0),
            PrecoPadrao = 33.90m,
            DuracaoMinutos = 112,
            Classificacao = "14 anos",
            Sinopse = "Uma jornalista retorna a sua cidade natal e encontra um segredo enterrado há décadas.",
            ImagemUrl = "https://images.unsplash.com/photo-1485846234645-a62644f84728?auto=format&fit=crop&w=1200&q=80"
        },
        new Filme
        {
            Nome = "A Última Sessão",
            Sala = "Sala 3 VIP",
            Cidade = "São Paulo",
            Diretor = "Marcos Vieira",
            Genero = "Drama",
            CapacidadeTotal = 140,
            DataSessao = new DateTime(2026, 11, 7, 20, 0, 0),
            PrecoPadrao = 44.90m,
            DuracaoMinutos = 122,
            Classificacao = "12 anos",
            Sinopse = "Um projecionista luta para manter vivo o cinema de rua onde viveu seus melhores anos.",
            ImagemUrl = "https://images.unsplash.com/photo-1489185076413-2e21a8911e29?auto=format&fit=crop&w=1200&q=80"
        }
    };

    foreach (var filme in demoEvents)
    {
        var exists = connection.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM Eventos WHERE Nome = @nome",
            new { nome = filme.Nome });

        if (exists > 0)
            continue;

        connection.Execute(@"
            INSERT INTO Eventos (Nome, LocalEvento, CidadeEvento, Artista, GeneroMusical, CapacidadeTotal, DataEvento, PrecoPadrao, DuracaoMinutos, Classificacao, Sinopse, ImagemUrl)
            VALUES (@nome, @sala, @cidade, @diretor, @genero, @capacidade, @data, @preco, @duracao, @classificacao, @sinopse, @imagem)", new
        {
            nome = filme.Nome,
            sala = filme.Sala,
            cidade = filme.Cidade,
            diretor = filme.Diretor,
            genero = filme.Genero,
            capacidade = filme.CapacidadeTotal,
            data = filme.DataSessao.ToString("s"),
            preco = filme.PrecoPadrao,
            duracao = filme.DuracaoMinutos,
            classificacao = filme.Classificacao,
            sinopse = filme.Sinopse,
            imagem = filme.ImagemUrl
        });
    }
}

static bool IsEmailSenderConfigured(string? smtpHost, string? smtpUser, string? smtpPassword, string? fromAddress)
{
    return !string.IsNullOrWhiteSpace(smtpHost) &&
           !string.IsNullOrWhiteSpace(smtpUser) &&
           !string.IsNullOrWhiteSpace(smtpPassword) &&
           !string.IsNullOrWhiteSpace(fromAddress);
}

static string GeneratePasswordResetCode()
{
    return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
}

static string HashPasswordResetCode(string code)
{
    using var sha256 = SHA256.Create();
    var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(code));
    return Convert.ToHexString(bytes);
}

static string MaskEmail(string email)
{
    var parts = email.Split('@', 2);
    if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]))
        return email;

    var user = parts[0];
    var domain = parts[1];
    if (user.Length <= 2)
        return $"{user[0]}***@{domain}";

    return $"{user[..2]}***@{domain}";
}

static string NormalizePaymentMethod(string? paymentMethod)
{
    var normalized = paymentMethod?.Trim();
    if (string.IsNullOrWhiteSpace(normalized))
        return "PIX";

    var allowedMethods = new[] { "PIX", "Cartão", "Dinheiro", "Boleto" };
    return allowedMethods.FirstOrDefault(method => string.Equals(method, normalized, StringComparison.OrdinalIgnoreCase))
        ?? "PIX";
}

static void SendPasswordResetEmail(
    string smtpHost,
    int smtpPort,
    string smtpUser,
    string smtpPassword,
    string fromAddress,
    string fromName,
    bool useSsl,
    string destinationEmail,
    string code,
    DateTime expiresAtUtc)
{
    using var message = new MailMessage();
    message.From = new MailAddress(fromAddress, fromName);
    message.To.Add(destinationEmail);
    message.Subject = "CineTop - redefinição de senha";
    message.Body = $"""
        Olá,

        Seu código de redefinição de senha é: {code}

        Esse código expira em {expiresAtUtc.ToLocalTime():dd/MM/yyyy HH:mm}.

        Se você não solicitou a redefinição, ignore este e-mail.
        """;
    message.IsBodyHtml = false;

    using var client = new SmtpClient(smtpHost, smtpPort)
    {
        EnableSsl = useSsl,
        Credentials = new NetworkCredential(smtpUser, smtpPassword)
    };

    client.Send(message);
}
