# Documentacao do CineTop

Esta pasta concentra os documentos principais do projeto CineTop: requisitos, historias de usuario e material de apoio para apresentacao.

## Visao geral

O CineTop e uma aplicacao web para compra e administracao de ingressos de cinema. O cliente pode se cadastrar, entrar no sistema, escolher filmes, selecionar assentos, revisar o carrinho, aplicar cupom opcionalmente e finalizar a compra. O administrador consegue cadastrar filmes, editar informacoes, enviar imagens do computador, gerenciar cupons, generos, cidades e acompanhar relatorios de vendas.

## Arquitetura

O projeto esta dividido em tres partes principais:

- API: `src/TicketPrime.API/CineTop.API.csproj`
- Aplicacao web: `src/TicketPrime.App/CineTop.App.csproj`
- Testes: `tests/TicketPrime.Tests/CineTop.Tests.csproj`

Mesmo que algumas pastas ainda tenham o nome historico `TicketPrime`, a identidade do sistema, os projetos e a documentacao estao voltados para o CineTop.

## Portas locais

- App Blazor: http://localhost:5075
- API: http://localhost:5248
- HTTPS da API em desenvolvimento: https://localhost:7188

## Principais modulos

### Clientes

- Cadastro com CPF, nome, e-mail e senha.
- Confirmacao de e-mail e senha na interface.
- Validacao de CPF duplicado.
- Validacao de e-mail duplicado.
- Login do cliente.
- Perfil do usuario.
- Consulta de compras/reservas.

### Filmes

- Listagem publica de filmes.
- Tela inicial com destaques.
- Detalhes do filme.
- Cadastro administrativo de filmes.
- Edicao administrativa em janela modal.
- Exclusao de filmes.
- Upload de imagem pelo computador do administrador.
- Cadastro e gerenciamento de generos.
- Cadastro e gerenciamento de cidades.

### Compras

- Selecionar assentos.
- Adicionar ingressos ao carrinho.
- Finalizar compra com ou sem cupom.
- Escolher forma de pagamento.
- Controlar assentos ocupados.
- Controlar capacidade da sala.
- Limitar a compra a ate 7 ingressos por cliente para o mesmo filme.

### Cupons

- Cadastro de cupons.
- Edicao de cupons.
- Exclusao de cupons.
- Validacao de valor minimo.
- Aplicacao de porcentagem de desconto.
- Compra permitida mesmo sem cupom.

### Administracao

- Login administrativo.
- Painel de controle de ingressos.
- Painel de relatorio de vendas.
- Ultimas compras.
- Filmes mais vendidos.
- Tabela administrativa com cliente, filme, sessao, data da compra, pagamento, valor, status, codigo do pedido e assentos.

## Banco de dados

O projeto usa SQLite. As principais tabelas sao:

- `Usuarios`
- `Eventos`
- `Reservas`
- `Cupons`
- `GenerosCatalogo`
- `CidadesCatalogo`
- `PasswordResetCodes`

No codigo, a tabela `Eventos` representa os filmes e sessoes de cinema.

## Endpoints principais

### Usuarios e autenticacao

- `POST /api/usuarios`
- `POST /api/auth/usuarios/cadastro`
- `POST /api/auth/usuarios/login`
- `POST /api/auth/admin/login`
- `GET /api/usuarios`
- `GET /api/usuarios/{cpf}/perfil`
- `PUT /api/usuarios/{cpf}/perfil`

### Filmes

- `GET /api/filmes`
- `GET /api/filmes/{id}`
- `POST /api/filmes`
- `PUT /api/admin/filmes/{id}`
- `DELETE /api/admin/filmes/{id}`
- `GET /api/filmes/{id}/assentos-ocupados`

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

### Catalogos administrativos

- `GET /api/admin/generos`
- `POST /api/admin/generos`
- `PUT /api/admin/generos/{nome}`
- `DELETE /api/admin/generos/{nome}`
- `GET /api/admin/cidades`
- `POST /api/admin/cidades`
- `PUT /api/admin/cidades/{nome}`
- `DELETE /api/admin/cidades/{nome}`

## Como rodar

API:

```powershell
dotnet run --project ".\src\TicketPrime.API\CineTop.API.csproj"
```

App:

```powershell
dotnet run --project ".\src\TicketPrime.App\CineTop.App.csproj"
```

Testes:

```powershell
dotnet test ".\tests\TicketPrime.Tests\CineTop.Tests.csproj"
```

## Documentos desta pasta

- `requisitos.md`: requisitos funcionais, nao funcionais e regras de negocio.
- `História de Usuário`: backlog completo em formato de epicos e historias.
- `Historia usuario`: resumo e guia de leitura das historias.
