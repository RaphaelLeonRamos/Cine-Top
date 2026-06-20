# Release Checklist Final - CineTop

- [x] Repositório organizado com `/docs`, `/db`, `/src` e `/tests`
- [x] README principal atualizado
- [x] Documentação geral em `docs/README.md`
- [x] Requisitos atualizados em `docs/requisitos.md`
- [x] Especificação criada em `docs/specs.md`
- [x] Histórias de usuário atualizadas
- [x] ADR atualizado em `docs/adr.md`
- [x] Documento operacional atualizado em `docs/operacao.md`
- [x] Guia Railway atualizado em `RAILWAY.md`
- [x] Script SQL salvo em `/db/script.sql`
- [x] API ASP.NET Core Minimal API implementada
- [x] App Blazor Server implementado
- [x] Cadastro, login, perfil e reservas de cliente
- [x] Cadastro, edição e exclusão de filmes no admin
- [x] Upload de imagem pelo computador
- [x] Gerenciamento de gêneros e cidades
- [x] Cupons com valor mínimo e desconto
- [x] Compra com ou sem cupom
- [x] Controle de assentos ocupados
- [x] Limite de 7 ingressos por CPF/filme
- [x] Controle de capacidade da sala
- [x] Relatório de vendas, últimas compras e filmes mais vendidos
- [x] Consultas SQL parametrizadas com Dapper
- [x] Credenciais administrativas por variável de ambiente em produção
- [x] Dockerfiles da API e do App
- [x] Testes xUnit criados

## Comandos de verificação

```powershell
dotnet build ".\CineTop.sln"
dotnet test ".\tests\TicketPrime.Tests\CineTop.Tests.csproj"
```
