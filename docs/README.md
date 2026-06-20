# Documentação do CineTop

Esta pasta reúne a documentação atual do CineTop, incluindo requisitos, especificação, histórias de usuário, decisão arquitetural, operação, riscos e apoio para entrega.

## Visão Geral

O CineTop é uma aplicação web de cinema para compra e gestão de ingressos. O cliente pode criar conta, fazer login, escolher filmes, selecionar assentos, revisar o carrinho, aplicar cupom opcionalmente e finalizar a compra. O administrador consegue gerenciar filmes, imagens, cupons, gêneros, cidades e relatórios de vendas.

## Documentos

| Arquivo | Finalidade |
| --- | --- |
| `requisitos.md` | Requisitos funcionais, não funcionais, regras de negócio e critérios gerais |
| `specs.md` | Especificação técnica/funcional consolidada do sistema |
| `História de Usuário` | Backlog completo por épicos e histórias |
| `Historia usuario` | Resumo das principais histórias para apresentação |
| `adr.md` | Decisões arquiteturais do projeto |
| `operacao.md` | Matriz de riscos, SLO, métricas e checklist operacional |
| `Raphael` | Backlog em formato de entrega acadêmica |

## Arquitetura

O projeto é dividido em:

- API: `src/TicketPrime.API/CineTop.API.csproj`
- App web: `src/TicketPrime.App/CineTop.App.csproj`
- Testes: `tests/TicketPrime.Tests/CineTop.Tests.csproj`

Mesmo com nomes históricos em algumas pastas, o sistema documentado e entregue é o CineTop.

## Portas Locais

- App Blazor: http://localhost:5075
- API HTTP: http://localhost:5248
- API HTTPS em desenvolvimento: https://localhost:7188

## Módulos

### Cliente

- Cadastro com CPF, nome, e-mail, confirmação de e-mail, senha e confirmação de senha.
- Login com e-mail ou CPF e senha.
- Botão para mostrar/ocultar senha.
- Perfil do usuário.
- Consulta de reservas/compras.

### Filmes

- Listagem pública.
- Página inicial com destaques.
- Página de detalhes.
- Cadastro administrativo.
- Edição em modal.
- Exclusão.
- Upload de imagem pelo computador.
- Catálogo de gêneros.
- Catálogo de cidades.

### Compra

- Escolha de assentos.
- Carrinho.
- Forma de pagamento.
- Compra sem cupom.
- Compra com cupom válido.
- Controle de assentos ocupados.
- Controle de capacidade.
- Limite de 7 ingressos por CPF para o mesmo filme.

### Administração

- Login administrativo.
- Painel de controle de ingressos.
- Painel de relatório de vendas.
- Últimas compras.
- Filmes mais vendidos.
- Tabela de vendas com cliente, filme, sessão, data, pagamento, valor, status, código e assentos.

## Banco de Dados

O projeto usa SQLite com Dapper. As tabelas principais são:

- `Usuarios`
- `Eventos`
- `Reservas`
- `Cupons`
- `GenerosCatalogo`
- `CidadesCatalogo`
- `PasswordResetCodes`

Observação: por histórico do banco, a tabela `Eventos` representa os filmes/sessões.

## Endpoints Principais

### Usuários e autenticação

- `POST /api/usuarios`
- `POST /api/auth/usuarios/cadastro`
- `POST /api/auth/usuarios/login`
- `POST /api/auth/usuarios/redefinir-senha/solicitar`
- `POST /api/auth/usuarios/redefinir-senha/confirmar`
- `POST /api/auth/admin/login`
- `GET /api/usuarios`
- `GET /api/usuarios/{cpf}/perfil`
- `PUT /api/usuarios/{cpf}/perfil`

### Filmes

- `GET /api/filmes`
- `GET /api/filmes/{id}`
- `GET /api/filmes/{id}/assentos-ocupados`
- `POST /api/filmes`
- `PUT /api/admin/filmes/{id}`
- `DELETE /api/admin/filmes/{id}`

### Cupons

- `GET /api/admin/cupons`
- `POST /api/cupons`
- `PUT /api/admin/cupons/{codigo}`
- `DELETE /api/admin/cupons/{codigo}`
- `POST /api/cupons/preview`

### Reservas e vendas

- `POST /api/reservas`
- `GET /api/reservas/{cpf}`
- `GET /api/admin/vendas`

### Catálogos administrativos

- `GET /api/admin/generos`
- `POST /api/admin/generos`
- `PUT /api/admin/generos/{nome}`
- `DELETE /api/admin/generos/{nome}`
- `GET /api/admin/cidades`
- `POST /api/admin/cidades`
- `PUT /api/admin/cidades/{nome}`
- `DELETE /api/admin/cidades/{nome}`

## Comandos Úteis

Rodar API:

```powershell
dotnet run --project ".\src\TicketPrime.API\CineTop.API.csproj"
```

Rodar App:

```powershell
dotnet run --project ".\src\TicketPrime.App\CineTop.App.csproj"
```

Rodar testes:

```powershell
dotnet test ".\tests\TicketPrime.Tests\CineTop.Tests.csproj"
```
