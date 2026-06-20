# ADR - Decisões Arquiteturais do CineTop

## Status

Aceito.

## Contexto

O CineTop é um projeto acadêmico de venda de ingressos de cinema. O sistema precisava ser simples de executar localmente, fácil de demonstrar, com baixo custo de infraestrutura e com separação mínima entre backend, frontend e testes.

Também era necessário atender a requisitos de segurança e AV2, como:

- evitar credenciais sensíveis fixas em produção;
- usar consultas SQL parametrizadas;
- proteger rotas administrativas;
- permitir testes automatizados;
- preparar publicação no Railway.

## Decisão 1 - ASP.NET Core Minimal API

Foi escolhido ASP.NET Core Minimal API para construir a API.

Motivos:

- reduz complexidade para o escopo acadêmico;
- facilita declarar rotas diretamente;
- integra bem com C# e .NET 9;
- permite validações rápidas antes de gravar no banco.

Consequências:

- positivo: implementação direta e fácil de demonstrar;
- negativo: o arquivo `Program.cs` concentra muitas responsabilidades e pode precisar ser dividido em camadas no futuro.

## Decisão 2 - Blazor Server

Foi escolhido Blazor Server para a aplicação web.

Motivos:

- permite usar C# também na interface;
- integra bem com modelos e serviços do projeto;
- reduz a necessidade de um frontend separado em JavaScript;
- atende ao escopo de cadastro, carrinho, admin e relatórios.

Consequências:

- positivo: mesma linguagem no App e na API;
- negativo: aplicações maiores podem exigir organização mais forte de componentes e estado.

## Decisão 3 - SQLite com Dapper

Foi escolhido SQLite como banco de dados e Dapper para acesso aos dados.

Motivos:

- SQLite roda localmente sem servidor externo;
- Dapper permite SQL direto e parametrizado;
- facilita apresentação e testes;
- o Railway pode persistir o arquivo do banco com volume.

Consequências:

- positivo: baixa complexidade e fácil execução;
- negativo: SQLite não é ideal para alto volume de concorrência;
- negativo: scripts e migrações precisam ser controlados manualmente.

## Decisão 4 - Tabela `Eventos` Representando Filmes

Por histórico do projeto, a tabela `Eventos` foi mantida, mas hoje representa filmes/sessões de cinema.

Motivos:

- evitar quebra no banco e no código já existente;
- reduzir risco próximo da entrega;
- manter compatibilidade com rotas legadas `/api/eventos`.

Consequências:

- positivo: menor retrabalho;
- negativo: nome técnico pode confundir novos leitores;
- mitigação: documentar que `Eventos` significa filmes/sessões no CineTop.

## Decisão 5 - API e App como Serviços Separados no Railway

Foi decidido publicar API e App como dois serviços.

Motivos:

- cada serviço possui Dockerfile próprio;
- o App pode receber a URL pública da API por variável de ambiente;
- a API pode usar volume persistente para SQLite.

Consequências:

- positivo: separação clara de responsabilidades;
- negativo: exige configurar `CineTopApi__BaseUrl` corretamente.

## Decisão 6 - Segurança por Variáveis de Ambiente

Credenciais administrativas e SMTP devem ser configuradas fora do código.

Motivos:

- evita expor senha/token no GitHub;
- atende ao requisito de segurança de código;
- permite trocar valores sem alterar o projeto.

Consequências:

- positivo: mais seguro para produção;
- negativo: deploy exige configuração correta no Railway.

## Alternativas Consideradas

- JavaScript puro: exigiria organizar frontend, backend e validações separadamente.
- Entity Framework: facilitaria mapeamento, mas aumentaria abstração para o escopo.
- Banco externo como PostgreSQL: melhor para produção real, mas mais complexo para apresentação.

## Resultado

A arquitetura atual atende ao objetivo acadêmico: sistema funcional, documentado, testável, com regras de negócio implementadas e preparado para publicação.
