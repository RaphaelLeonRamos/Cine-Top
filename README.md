# CineTop

CineTop e um sistema web para venda e gerenciamento de ingressos de cinema. O projeto permite que clientes criem conta, escolham filmes, selecionem assentos, apliquem cupons quando quiserem e finalizem compras. Tambem possui area administrativa para gerenciar filmes, cupons, generos, cidades e acompanhar relatorios de vendas.
## Integrantes

- Raphael Leon Ramos da Silva - 06004469
- Julio Henrique Oliveira Carvalho - 06010951
- Lian da Silva - 06010870
## Tecnologias usadas

- C#: linguagem principal do backend, frontend Blazor e regras de negocio.
- .NET 9: framework base da solucao.
- ASP.NET Core: usado na API HTTP.
- Blazor Server com Razor: usado na aplicacao web.
- HTML e CSS: usados na estrutura visual das telas.
- SQLite: banco de dados local do projeto.
- Dapper: acesso direto ao banco de dados.
- xUnit: testes automatizados.
- Docker: preparo para publicacao no Railway.

## Estrutura do projeto

```text
CineTop.sln
src/
  TicketPrime.API/
    CineTop.API.csproj
  TicketPrime.App/
    CineTop.App.csproj
tests/
  TicketPrime.Tests/
    CineTop.Tests.csproj
docs/
  requisitos.md
  História de Usuário
  Historia usuario
RAILWAY.md
Dockerfile.api
Dockerfile.app
```

Os nomes de algumas pastas ainda mantem `TicketPrime` por historico do projeto, mas os projetos, telas e documentacao estao padronizados visualmente como CineTop.

## Funcionalidades principais

- Cadastro de cliente com CPF, nome, e-mail, confirmacao de e-mail, senha e confirmacao de senha.
- Validacao de CPF e e-mail duplicados.
- Login de cliente e login administrativo.
- Perfil do usuario com dados pessoais.
- Listagem de filmes em cartaz.
- Pagina de detalhes do filme.
- Escolha de assentos.
- Carrinho de compra.
- Compra com ou sem cupom.
- Limite de ate 7 ingressos por cliente para o mesmo filme.
- Controle de capacidade da sala.
- Cadastro, edicao e exclusao de filmes no painel administrativo.
- Upload de imagem do filme pelo computador do administrador.
- Cadastro, edicao e exclusao de cupons.
- Gerenciamento de generos de filme.
- Gerenciamento de cidades.
- Consulta de reservas do cliente.
- Relatorio administrativo de vendas.
- Visualizacao de ultimas compras.
- Visualizacao dos filmes mais vendidos.

## Como rodar localmente

Abra dois terminais dentro da pasta do projeto:

```powershell
cd "C:\Users\rapha\OneDrive\Área de Trabalho\Curso_Video\CineTop\TicketPrime (1)\TicketPrime (1)\TicketPrime"
```

Terminal 1, para iniciar a API:

```powershell
dotnet run --project ".\src\TicketPrime.API\CineTop.API.csproj"
```

Terminal 2, para iniciar o site:

```powershell
dotnet run --project ".\src\TicketPrime.App\CineTop.App.csproj"
```

Depois acesse:

- Site: http://localhost:5075
- API: http://localhost:5248

## Como testar

```powershell
dotnet test ".\tests\TicketPrime.Tests\CineTop.Tests.csproj"
```

## Acesso administrativo

Em ambiente local de desenvolvimento, o projeto pode usar credenciais de teste para facilitar a apresentacao. Em ambiente publicado, configure as variaveis de ambiente:

- `AdminAccess__Login`
- `AdminAccess__Password`
- `AdminAccess__Token`

Isso evita deixar dados sensiveis fixos no codigo.

## Publicacao no Railway

O projeto ja possui arquivos de apoio para publicacao:

- `Dockerfile.api`
- `Dockerfile.app`
- `RAILWAY.md`

No Railway, a API e o App devem ser publicados como servicos separados. A API precisa de volume persistente para manter o banco SQLite.

Variaveis principais da API:

- `ASPNETCORE_ENVIRONMENT=Production`
- `Database__Path=/data/CineTop.db`
- `AdminAccess__Login=...`
- `AdminAccess__Password=...`
- `AdminAccess__Token=...`

Variavel principal do App:

- `CineTopApi__BaseUrl=https://url-da-api-no-railway/`

## Documentacao

- Requisitos do sistema: `docs/requisitos.md`
- Historias de usuario: `docs/História de Usuário`
- Guia resumido de historias: `docs/Historia usuario`
- Passo a passo Railway: `RAILWAY.md`
