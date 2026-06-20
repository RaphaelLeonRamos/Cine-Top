# Requisitos do Sistema CineTop

## Objetivo

O CineTop deve permitir a venda de ingressos de cinema pela web, com cadastro de clientes, autenticação, catálogo de filmes, escolha de assentos, carrinho, cupons, reservas e painel administrativo com relatórios.

## Perfis

- Cliente: pessoa que cria conta, compra ingressos e consulta reservas.
- Administrador: pessoa que gerencia filmes, cupons, gêneros, cidades e vendas.

## Requisitos Funcionais

### RF01 - Cadastro de cliente

O sistema deve permitir cadastro com CPF, nome, e-mail e senha.

Critérios:

- CPF, nome, e-mail e senha são obrigatórios.
- A tela deve solicitar confirmação de e-mail.
- A tela deve solicitar confirmação de senha.
- O sistema deve bloquear CPF duplicado.
- O sistema deve bloquear e-mail duplicado.
- A senha deve ser armazenada como hash.

### RF02 - Login de cliente

O sistema deve permitir login com e-mail/CPF e senha.

Critérios:

- Credenciais válidas liberam acesso.
- Credenciais inválidas exibem mensagem de erro.
- A tela deve permitir mostrar ou ocultar a senha.

### RF03 - Perfil do cliente

O sistema deve permitir consulta e atualização de dados pessoais.

Critérios:

- O cliente deve visualizar CPF, nome, e-mail e dados complementares.
- O cliente deve atualizar campos permitidos no perfil.

### RF04 - Redefinição de senha pela API

A API deve possuir endpoints para solicitação e confirmação de código de redefinição.

Critérios:

- O código deve expirar.
- O código deve ter limite de tentativas inválidas.
- Em produção, o envio por e-mail depende de configuração SMTP.
- Em desenvolvimento, a API pode retornar código de apoio para teste.

### RF05 - Listagem de filmes

O sistema deve exibir os filmes disponíveis.

Critérios:

- A página inicial deve mostrar destaques.
- O catálogo deve exibir nome, imagem, gênero, cidade, sala, data, horário e preço.
- O cliente deve conseguir acessar detalhes do filme.

### RF06 - Detalhes do filme

O sistema deve mostrar informações completas do filme.

Critérios:

- A tela deve exibir sinopse, classificação, duração, sessão, sala, preço e imagem.
- A tela deve permitir iniciar a compra.

### RF07 - Cadastro de filme

O administrador deve cadastrar filmes pelo painel administrativo.

Critérios:

- O cadastro deve conter nome, diretor, sala, cidade, gênero, capacidade, preço, data, horário, duração, classificação, sinopse e imagem.
- A imagem deve poder ser escolhida do computador do administrador.
- Cidade e gênero devem poder ser selecionados de catálogos.

### RF08 - Edição de filme

O administrador deve editar filmes existentes.

Critérios:

- A edição deve abrir em modal.
- O administrador deve alterar dados principais.
- O administrador deve poder trocar a imagem.

### RF09 - Exclusão de filme

O administrador deve excluir filmes quando necessário.

Critérios:

- O sistema deve tratar reservas relacionadas para não quebrar integridade do banco.
- Após exclusão, o filme não deve aparecer na listagem administrativa/pública.

### RF10 - Gerenciamento de gêneros

O administrador deve cadastrar, selecionar, editar e excluir gêneros.

Critérios:

- Gênero cadastrado fica disponível para seleção.
- Gênero escrito errado pode ser editado.
- Exclusão deve ser bloqueada quando o item estiver em uso.

### RF11 - Gerenciamento de cidades

O administrador deve cadastrar, selecionar, editar e excluir cidades.

Critérios:

- Cidade cadastrada fica disponível para seleção.
- Cidade escrita errada pode ser editada.
- Exclusão deve ser bloqueada quando o item estiver em uso.

### RF12 - Gestão de cupons

O administrador deve cadastrar, editar e excluir cupons.

Critérios:

- Cupom deve ter código, porcentagem de desconto e valor mínimo.
- Código duplicado deve ser bloqueado.
- Cupom inválido deve exibir mensagem adequada.

### RF13 - Prévia de cupom

O cliente deve conseguir aplicar cupom antes de finalizar a compra.

Critérios:

- Cupom válido deve calcular desconto.
- Cupom abaixo do valor mínimo não deve aplicar desconto.
- Cupom inexistente deve retornar erro.

### RF14 - Compra sem cupom

O cliente deve poder comprar ingressos sem aplicar cupom.

Critérios:

- Campo de cupom vazio não pode bloquear a finalização.
- O valor final deve ser igual ao total original.

### RF15 - Escolha de assentos

O cliente deve selecionar assentos para a sessão.

Critérios:

- Assentos ocupados devem aparecer bloqueados.
- O sistema deve impedir assentos duplicados no mesmo pedido.
- Assentos selecionados devem ser salvos na reserva.

### RF16 - Carrinho de compra

O cliente deve revisar os ingressos antes de finalizar.

Critérios:

- O carrinho deve mostrar filme, sessão, assentos, quantidade e total.
- Deve haver opção de continuar explorando.
- Deve haver opção de finalizar compra.

### RF17 - Reserva/compra de ingresso

O sistema deve registrar a compra do cliente.

Critérios:

- A reserva deve conter CPF, filme, assentos, quantidade, preço unitário, total, data, forma de pagamento e status.
- A compra deve retornar sucesso ou mensagem de erro clara.

### RF18 - Consulta de reservas

O cliente deve consultar suas compras.

Critérios:

- A consulta deve retornar reservas do CPF informado.
- A resposta deve incluir nome do filme, assentos, valor e data.

### RF19 - Limite por cliente

O sistema deve limitar a compra por CPF e filme.

Critérios:

- O limite atual é de até 7 ingressos por CPF para o mesmo filme.
- Compras acima do limite devem ser bloqueadas.

### RF20 - Controle de capacidade

O sistema deve impedir venda acima da capacidade da sala.

Critérios:

- A API deve somar ingressos já vendidos.
- A API deve comparar o total vendido com a capacidade do filme/sessão.

### RF21 - Relatório de vendas

O administrador deve visualizar relatórios de venda.

Critérios:

- Mostrar total vendido.
- Mostrar ingressos vendidos.
- Mostrar pagamentos por tipo.
- Mostrar últimas compras.
- Mostrar filmes mais vendidos.
- Mostrar tabela com cliente, filme, sessão, data, pagamento, valor, status, código e assentos.

### RF22 - Login administrativo

O administrador deve acessar o painel administrativo.

Critérios:

- Login e senha devem ser validados.
- Em produção, login, senha e token devem vir de variáveis de ambiente.
- Rotas administrativas devem exigir token.

### RF23 - Deploy

O sistema deve estar preparado para Railway.

Critérios:

- API deve possuir Dockerfile.
- App deve possuir Dockerfile.
- API deve aceitar caminho do banco por variável de ambiente.
- App deve aceitar URL da API por variável de ambiente.
- Banco SQLite deve usar volume persistente em produção.

## Requisitos Não Funcionais

### RNF01 - Usabilidade

As mensagens devem ser claras e as telas devem orientar o usuário.

### RNF02 - Responsividade

As telas devem funcionar em desktop e telas menores.

### RNF03 - Segurança

Credenciais sensíveis não podem ficar fixas no código em produção.

### RNF04 - Persistência

Os dados devem ser armazenados em SQLite e preservados em produção com volume.

### RNF05 - Manutenibilidade

O projeto deve manter separação entre API, App e testes.

### RNF06 - Testabilidade

Regras de negócio principais devem ter testes automatizados.

### RNF07 - Observabilidade básica

Falhas de compra, cupom, capacidade e autenticação devem retornar mensagens rastreáveis durante testes.

## Regras de Negócio

- CPF não pode ser duplicado.
- E-mail não pode ser duplicado.
- Confirmação de e-mail deve bater com o e-mail.
- Confirmação de senha deve bater com a senha.
- Senha deve ser salva com hash.
- Compra pode ser feita sem cupom.
- Cupom válido aplica porcentagem de desconto.
- Cupom deve respeitar valor mínimo.
- Cliente pode comprar até 7 ingressos por CPF para o mesmo filme.
- Sala não pode vender acima da capacidade.
- Assento ocupado não pode ser vendido novamente.
- Assentos repetidos no mesmo pedido devem ser bloqueados.
- Filme excluído deve tratar reservas associadas.
- Rotas administrativas devem exigir token.
- Em produção, credenciais administrativas devem vir do ambiente.

## Dados Principais

### Usuários

- CPF
- Nome
- E-mail
- SenhaHash
- Sobrenome
- País
- Documento
- Telefone
- Data de nascimento
- Sexo

### Filmes

- Id
- Nome
- Sala
- Cidade
- Diretor
- Gênero
- Capacidade
- Data e horário
- Preço
- Duração
- Classificação
- Sinopse
- Imagem

### Reservas

- Id
- CPF do usuário
- Id do filme
- Cupom
- Assentos
- Quantidade
- Preço unitário
- Valor final
- Data da reserva
- Forma de pagamento
- Status do pagamento
- Status do ingresso

### Cupons

- Código
- Porcentagem de desconto
- Valor mínimo

## Critérios Gerais de Aceite

- Projeto compila sem erros.
- Testes automatizados passam.
- API responde em `http://localhost:5248`.
- App responde em `http://localhost:5075`.
- Cliente consegue comprar com cupom.
- Cliente consegue comprar sem cupom.
- Administrador consegue gerenciar filmes, gêneros, cidades e cupons.
- Administrador consegue consultar relatório de vendas.
- Documentação está alinhada ao tema de cinema.
