# Especificação Técnica e Funcional - CineTop

## 1. Resumo

O CineTop é uma solução web para venda de ingressos de cinema. A solução possui uma API em ASP.NET Core Minimal API, uma aplicação web em Blazor Server e banco SQLite acessado com Dapper.

## 2. Componentes

| Componente | Projeto | Responsabilidade |
| --- | --- | --- |
| API | `src/TicketPrime.API/CineTop.API.csproj` | Rotas HTTP, regras de negócio, validações e persistência |
| App | `src/TicketPrime.App/CineTop.App.csproj` | Interface do cliente e do administrador |
| Testes | `tests/TicketPrime.Tests/CineTop.Tests.csproj` | Testes das regras principais |

## 3. Portas

- API HTTP: `http://localhost:5248`
- API HTTPS: `https://localhost:7188`
- App: `http://localhost:5075`

## 4. Fluxos Principais

### 4.1 Cadastro e login

1. Cliente informa CPF, nome, e-mail e senha.
2. App valida confirmação de e-mail e senha.
3. API verifica CPF/e-mail duplicados.
4. API salva usuário com senha em hash.
5. Cliente faz login e passa a ter sessão no App.

### 4.2 Compra

1. Cliente escolhe filme.
2. Cliente seleciona assentos.
3. App envia itens para o carrinho.
4. Cliente pode aplicar cupom ou finalizar sem cupom.
5. API valida assentos, capacidade, limite de 7 ingressos e cupom.
6. API grava reserva.
7. App exibe retorno da compra.

### 4.3 Administração de filmes

1. Administrador faz login.
2. App armazena token administrativo em estado de sessão.
3. Administrador cadastra, edita ou exclui filme.
4. API exige token nas rotas administrativas.
5. Imagens podem ser enviadas pelo computador e armazenadas como conteúdo usado pelo App.

### 4.4 Relatório de vendas

1. Administrador acessa a tela de vendas.
2. App chama `GET /api/admin/vendas`.
3. API retorna indicadores, últimas compras e filmes mais vendidos.
4. App exibe cards e tabela de pedidos.

## 5. Endpoints

### Autenticação e usuários

| Método | Rota | Uso |
| --- | --- | --- |
| `POST` | `/api/usuarios` | Cadastro simples legado |
| `POST` | `/api/auth/usuarios/cadastro` | Cadastro completo |
| `POST` | `/api/auth/usuarios/login` | Login do cliente |
| `POST` | `/api/auth/usuarios/redefinir-senha/solicitar` | Solicitar código de redefinição |
| `POST` | `/api/auth/usuarios/redefinir-senha/confirmar` | Confirmar código e trocar senha |
| `POST` | `/api/auth/admin/login` | Login administrativo |
| `GET` | `/api/usuarios` | Listar usuários |
| `GET` | `/api/usuarios/{cpf}/perfil` | Consultar perfil |
| `PUT` | `/api/usuarios/{cpf}/perfil` | Atualizar perfil |

### Filmes

| Método | Rota | Uso |
| --- | --- | --- |
| `GET` | `/api/filmes` | Listar filmes |
| `GET` | `/api/filmes/{id}` | Detalhar filme |
| `GET` | `/api/filmes/{id}/assentos-ocupados` | Consultar assentos ocupados |
| `POST` | `/api/filmes` | Cadastrar filme |
| `PUT` | `/api/admin/filmes/{id}` | Editar filme |
| `DELETE` | `/api/admin/filmes/{id}` | Excluir filme |

### Cupons

| Método | Rota | Uso |
| --- | --- | --- |
| `GET` | `/api/admin/cupons` | Listar cupons |
| `POST` | `/api/cupons` | Cadastrar cupom |
| `PUT` | `/api/admin/cupons/{codigo}` | Editar cupom |
| `DELETE` | `/api/admin/cupons/{codigo}` | Excluir cupom |
| `POST` | `/api/cupons/preview` | Calcular desconto |

### Reservas e relatórios

| Método | Rota | Uso |
| --- | --- | --- |
| `POST` | `/api/reservas` | Finalizar compra |
| `GET` | `/api/reservas/{cpf}` | Consultar reservas do cliente |
| `GET` | `/api/admin/vendas` | Relatório administrativo |

### Catálogos

| Método | Rota | Uso |
| --- | --- | --- |
| `GET` | `/api/admin/generos` | Listar gêneros |
| `POST` | `/api/admin/generos` | Criar gênero |
| `PUT` | `/api/admin/generos/{nome}` | Editar gênero |
| `DELETE` | `/api/admin/generos/{nome}` | Excluir gênero |
| `GET` | `/api/admin/cidades` | Listar cidades |
| `POST` | `/api/admin/cidades` | Criar cidade |
| `PUT` | `/api/admin/cidades/{nome}` | Editar cidade |
| `DELETE` | `/api/admin/cidades/{nome}` | Excluir cidade |

## 6. Banco de Dados

O SQLite é usado para simplificar execução local e apresentação. A API cria/atualiza tabelas necessárias na inicialização.

Tabelas:

- `Usuarios`
- `Eventos`
- `Reservas`
- `Cupons`
- `GenerosCatalogo`
- `CidadesCatalogo`
- `PasswordResetCodes`

## 7. Segurança

- Consultas com Dapper usam parâmetros nomeados.
- Senhas de clientes são salvas com hash.
- Rotas administrativas exigem token.
- Em produção, token, login e senha administrativos vêm de variáveis de ambiente.
- Senhas de SMTP/Gmail não devem ser versionadas.

## 8. Deploy

O Railway deve usar dois serviços:

- API com `Dockerfile.api`.
- App com `Dockerfile.app`.

Variáveis principais:

- `Database__Path=/data/CineTop.db`
- `CineTopApi__BaseUrl=https://url-da-api/`
- `AdminAccess__Login`
- `AdminAccess__Password`
- `AdminAccess__Token`

## 9. Testes

Os testes ficam em `tests/TicketPrime.Tests`. O comando principal é:

```powershell
dotnet test ".\tests\TicketPrime.Tests\CineTop.Tests.csproj"
```

## 10. Limitações Conhecidas

- A tabela `Eventos` ainda representa filmes por histórico do projeto.
- SQLite é adequado para demonstração e projeto acadêmico, mas pode exigir outro banco em produção com alto volume.
- A redefinição por e-mail depende de SMTP configurado.
