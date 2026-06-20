# CineTop

CineTop é um sistema web para venda e gerenciamento de ingressos de cinema. A aplicação atende dois perfis principais: cliente, que compra ingressos e acompanha reservas, e administrador, que gerencia filmes, cupons, cidades, gêneros e relatórios de vendas.

## Integrantes

- Raphael Leon Ramos da Silva - 06004469
- Julio Henrique Oliveira Carvalho - 06010951
- Lian da Silva - 06010870

## Escopo Atual

- Cadastro de cliente com CPF, nome, e-mail, confirmação de e-mail, senha e confirmação de senha.
- Login de cliente e login administrativo.
- Botões para mostrar ou ocultar senha nas telas de login/cadastro.
- Validação de CPF e e-mail duplicados.
- Perfil do usuário com dados pessoais.
- Catálogo de filmes, tela inicial, detalhes do filme e imagens temáticas de cinema.
- Escolha de assentos, carrinho e finalização de compra.
- Compra com cupom válido ou sem cupom.
- Limite de até 7 ingressos por CPF para o mesmo filme.
- Controle de capacidade da sala e bloqueio de assentos já ocupados.
- Painel administrativo para cadastrar, editar e excluir filmes.
- Edição de filme em janela modal.
- Upload de imagem pelo computador do administrador.
- Gerenciamento de gêneros e cidades com criar, selecionar, editar e excluir.
- Cadastro, edição e exclusão de cupons.
- Relatório administrativo de vendas com últimas compras e filmes mais vendidos.
- Preparação para deploy no Railway com Docker.

## Tecnologias

| Tecnologia | Uso no projeto |
| --- | --- |
| C# | Linguagem principal da API, regras de negócio e aplicação Blazor |
| .NET 9 | Framework base da solução |
| ASP.NET Core Minimal API | Endpoints HTTP da API |
| Blazor Server e Razor | Interface web do cliente e do administrador |
| HTML/CSS | Estrutura visual, responsividade e identidade do CineTop |
| SQLite | Banco de dados local e persistência simples |
| Dapper | Consultas SQL parametrizadas |
| xUnit | Testes automatizados das regras principais |
| Docker | Empacotamento para publicação |
| Railway | Plataforma prevista para deploy |

## Estrutura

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
  README.md
  requisitos.md
  specs.md
  História de Usuário
  Historia usuario
  adr.md
  operacao.md
RAILWAY.md
Dockerfile.api
Dockerfile.app
```

Algumas pastas ainda mantêm o nome histórico `TicketPrime`, mas a identidade, os projetos, as telas e a documentação foram padronizados como CineTop.

## Como Rodar Localmente

Abra dois terminais na pasta do projeto:

```powershell
cd "C:\Users\rapha\OneDrive\Área de Trabalho\Curso_Video\CineTop\TicketPrime (1)\TicketPrime (1)\TicketPrime"
```

Terminal 1, API:

```powershell
dotnet run --project ".\src\TicketPrime.API\CineTop.API.csproj"
```

Terminal 2, App:

```powershell
dotnet run --project ".\src\TicketPrime.App\CineTop.App.csproj"
```

Acesse:

- App: http://localhost:5075
- API: http://localhost:5248
- HTTPS da API em desenvolvimento: https://localhost:7188

## Como Testar

```powershell
dotnet test ".\tests\TicketPrime.Tests\CineTop.Tests.csproj"
```

## Acesso Administrativo

Em desenvolvimento, a API pode usar credenciais locais para facilitar a demonstração. Em produção, configure obrigatoriamente:

- `AdminAccess__Login`
- `AdminAccess__Password`
- `AdminAccess__Token`

Esses valores não devem ser gravados diretamente no código.

## Deploy no Railway

O projeto está preparado para dois serviços:

- `CineTop.API` usando `Dockerfile.api`
- `CineTop.App` usando `Dockerfile.app`

Consulte [RAILWAY.md](RAILWAY.md) para variáveis de ambiente, volume do banco e ordem de publicação.

## Documentação

- [Documentação geral](docs/README.md)
- [Requisitos](docs/requisitos.md)
- [Especificação técnica e funcional](docs/specs.md)
- [Histórias de usuário](<docs/História de Usuário>)
- [Guia resumido de histórias](<docs/Historia usuario>)
- [ADR](docs/adr.md)
- [Operação e riscos](docs/operacao.md)
