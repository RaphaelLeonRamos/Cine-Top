# Requisitos do Sistema CineTop

## Objetivo

O CineTop tem como objetivo permitir a venda de ingressos de cinema pela web, oferecendo cadastro de clientes, catalogo de filmes, escolha de assentos, carrinho, cupons, compras e painel administrativo com controle de filmes e relatorios de vendas.

## Perfis de usuario

- Cliente: pessoa que se cadastra, compra ingressos e consulta suas reservas.
- Administrador: pessoa responsavel por gerenciar filmes, cidades, generos, cupons e relatorios.

## Requisitos funcionais

### RF01 - Cadastro de cliente

O sistema deve permitir que um cliente crie conta informando CPF, nome, e-mail e senha.

Criterios:

- O CPF deve ser obrigatorio.
- O nome deve ser obrigatorio.
- O e-mail deve ser obrigatorio.
- A senha deve ser obrigatoria.
- A interface deve solicitar confirmacao de e-mail.
- A interface deve solicitar confirmacao de senha.
- O sistema deve impedir cadastro com CPF ja existente.
- O sistema deve impedir cadastro com e-mail ja existente.

### RF02 - Login de cliente

O sistema deve permitir que o cliente acesse sua conta usando e-mail e senha.

Criterios:

- O sistema deve validar as credenciais.
- O sistema deve exibir mensagem quando o login falhar.
- A tela deve permitir mostrar ou ocultar a senha digitada.

### RF03 - Perfil do cliente

O sistema deve permitir que o cliente visualize e atualize seus dados pessoais.

Criterios:

- O cliente deve conseguir consultar CPF, nome, e-mail e dados complementares.
- O cliente deve conseguir atualizar informacoes permitidas pelo sistema.

### RF04 - Listagem de filmes

O sistema deve exibir os filmes disponiveis para compra.

Criterios:

- A tela inicial deve mostrar filmes em destaque.
- A listagem deve exibir nome, imagem, genero, cidade, sala, data, horario e preco.
- O cliente deve conseguir acessar a pagina de detalhes do filme.

### RF05 - Detalhes do filme

O sistema deve exibir uma pagina com informacoes completas do filme.

Criterios:

- A pagina deve mostrar sinopse, classificacao, duracao, sessao, sala, preco e imagem.
- A pagina deve permitir iniciar o fluxo de compra.

### RF06 - Cadastro de filme

O administrador deve conseguir cadastrar filmes pelo painel administrativo.

Criterios:

- O cadastro deve possuir nome, diretor, sala, cidade, genero, capacidade, preco, data, horario, duracao, classificacao, sinopse e imagem.
- A imagem deve poder ser selecionada do computador do administrador.
- Cidade e genero devem ser escolhidos a partir de catalogos gerenciaveis.

### RF07 - Edicao de filme

O administrador deve conseguir editar filmes existentes.

Criterios:

- A edicao deve abrir em janela modal.
- O administrador deve conseguir alterar os principais dados do filme.
- O administrador deve conseguir trocar a imagem pelo computador.

### RF08 - Exclusao de filme

O administrador deve conseguir excluir filmes.

Criterios:

- O sistema deve tratar reservas relacionadas antes da exclusao.
- O sistema nao deve quebrar o banco ao remover um filme com compras associadas.

### RF09 - Gerenciamento de generos

O administrador deve conseguir gerenciar generos de filme.

Criterios:

- O administrador deve conseguir cadastrar genero.
- O administrador deve conseguir selecionar genero cadastrado.
- O administrador deve conseguir editar genero escrito incorretamente.
- O administrador deve conseguir excluir genero quando for permitido.

### RF10 - Gerenciamento de cidades

O administrador deve conseguir gerenciar cidades.

Criterios:

- O administrador deve conseguir cadastrar cidade.
- O administrador deve conseguir selecionar cidade cadastrada.
- O administrador deve conseguir editar cidade escrita incorretamente.
- O administrador deve conseguir excluir cidade quando for permitido.

### RF11 - Cadastro e manutencao de cupons

O administrador deve conseguir cadastrar, editar e excluir cupons de desconto.

Criterios:

- O cupom deve possuir codigo, porcentagem de desconto e valor minimo.
- O sistema deve validar o valor minimo antes de aplicar o desconto.

### RF12 - Carrinho de compra

O cliente deve conseguir revisar os ingressos antes de finalizar.

Criterios:

- O carrinho deve exibir filme, sessao, assentos, quantidade e total.
- O cliente deve conseguir continuar comprando.
- O cliente deve conseguir finalizar sem cupom.
- O cliente deve conseguir finalizar com cupom valido.

### RF13 - Escolha de assentos

O cliente deve conseguir selecionar assentos para a sessao.

Criterios:

- O sistema deve exibir assentos disponiveis.
- O sistema deve bloquear assentos ja comprados.
- O sistema deve salvar os assentos na reserva.

### RF14 - Compra de ingresso

O cliente deve conseguir comprar ingressos para um filme.

Criterios:

- O sistema deve registrar CPF do cliente, filme, quantidade, assentos, valor final, data da compra e forma de pagamento.
- O sistema deve aceitar compra sem cupom.
- O sistema deve aplicar desconto quando houver cupom valido.
- O sistema deve registrar status de pagamento e status do ingresso.

### RF15 - Consulta de reservas

O cliente deve conseguir consultar suas compras.

Criterios:

- A consulta deve retornar os ingressos relacionados ao CPF do cliente.
- A resposta deve incluir o nome do filme.
- A resposta deve incluir assentos e valor pago.

### RF16 - Controle de limite por cliente

O sistema deve limitar a quantidade de ingressos por cliente no mesmo filme.

Criterios:

- O limite atual deve ser de ate 7 ingressos por CPF para o mesmo filme.
- O sistema deve bloquear compras acima do limite.

### RF17 - Controle de capacidade

O sistema deve impedir venda acima da capacidade da sala.

Criterios:

- O sistema deve verificar a capacidade antes de confirmar a compra.
- O sistema deve considerar ingressos ja vendidos para a sessao.

### RF18 - Relatorio de vendas

O administrador deve conseguir consultar relatorios de vendas.

Criterios:

- O relatorio deve mostrar total vendido.
- O relatorio deve mostrar ingressos vendidos.
- O relatorio deve mostrar pagamentos por forma de pagamento.
- O relatorio deve mostrar ultimas compras.
- O relatorio deve mostrar filmes mais vendidos.
- O relatorio deve exibir tabela com cliente, filme, sessao, compra, pagamento, valor, status, codigo e assentos.

### RF19 - Login administrativo

O administrador deve conseguir acessar o painel administrativo.

Criterios:

- O login administrativo deve validar usuario e senha.
- Em producao, as credenciais devem vir de variaveis de ambiente.
- A tela deve permitir mostrar ou ocultar a senha digitada.

### RF20 - Publicacao

O sistema deve estar preparado para publicacao no Railway.

Criterios:

- A API deve possuir Dockerfile.
- O App deve possuir Dockerfile.
- A API deve aceitar caminho de banco via variavel de ambiente.
- A API deve usar volume persistente para o banco SQLite em producao.
- O App deve aceitar a URL da API por variavel de ambiente.

## Requisitos nao funcionais

### RNF01 - Usabilidade

As telas devem ser claras, com mensagens de erro compreensiveis para o usuario.

### RNF02 - Responsividade

O sistema deve funcionar em telas de desktop e em telas menores.

### RNF03 - Seguranca

O sistema nao deve depender de credenciais sensiveis fixas no codigo em ambiente de producao.

### RNF04 - Persistencia

Os dados devem ser armazenados em SQLite e preservados em ambiente de publicacao usando volume persistente.

### RNF05 - Manutenibilidade

O sistema deve manter separacao entre API, aplicacao web e testes.

### RNF06 - Testabilidade

As principais regras de negocio devem ter testes automatizados.

## Regras de negocio

- Um CPF nao pode ser cadastrado mais de uma vez.
- Um e-mail nao pode ser cadastrado mais de uma vez.
- A confirmacao de e-mail deve ser igual ao e-mail digitado.
- A confirmacao de senha deve ser igual a senha digitada.
- A compra pode ser finalizada sem cupom.
- Cupom invalido nao deve impedir a compra sem desconto.
- Cupom valido deve aplicar desconto conforme porcentagem configurada.
- Cupom deve respeitar valor minimo.
- O cliente pode comprar ate 7 ingressos para o mesmo filme.
- A sala nao pode vender acima da capacidade.
- Assentos ja comprados nao podem ser vendidos novamente.
- Filme excluido deve tratar reservas associadas sem quebrar o banco.

## Requisitos de dados

### Usuarios

- CPF
- Nome
- E-mail
- Senha protegida por hash
- Dados complementares de perfil

### Filmes

- Id
- Nome
- Sala
- Cidade
- Diretor
- Genero
- Capacidade
- Data e horario da sessao
- Preco
- Duracao
- Classificacao
- Sinopse
- Imagem

### Reservas

- Id
- CPF do usuario
- Id do filme
- Cupom utilizado
- Assentos
- Quantidade
- Preco unitario
- Valor final pago
- Data da reserva
- Forma de pagamento
- Status do pagamento
- Status do ingresso

### Cupons

- Codigo
- Porcentagem de desconto
- Valor minimo

## Criterios gerais de aceite

- O projeto deve compilar sem erros.
- A API deve responder nas rotas principais.
- O App deve abrir corretamente em `http://localhost:5075`.
- A API deve abrir corretamente em `http://localhost:5248`.
- O cliente deve conseguir comprar ingresso sem cupom.
- O cliente deve conseguir comprar ingresso com cupom valido.
- O administrador deve conseguir cadastrar e editar filmes.
- O administrador deve conseguir consultar relatorios de venda.
- As informacoes do sistema devem estar alinhadas ao tema de cinema.
