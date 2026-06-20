# Deploy do CineTop no Railway

O CineTop deve ser publicado como dois serviços separados:

1. `CineTop.API`
2. `CineTop.App`

## 1. Serviço da API

Use o arquivo:

```text
Dockerfile.api
```

Variáveis obrigatórias:

```text
ASPNETCORE_ENVIRONMENT=Production
Database__Path=/data/CineTop.db
AdminAccess__Token=troque-por-um-token-grande-e-secreto
AdminAccess__Login=troque-o-login-do-admin
AdminAccess__Password=troque-a-senha-do-admin
```

Volume obrigatório para persistência do SQLite:

```text
/data
```

Sem esse volume, o banco pode ser perdido em redeploy ou reinício.

## 2. Serviço do App

Use o arquivo:

```text
Dockerfile.app
```

Variáveis obrigatórias:

```text
ASPNETCORE_ENVIRONMENT=Production
CineTopApi__BaseUrl=https://URL-DA-API-NO-RAILWAY/
```

Depois de publicar a API, copie a URL pública dela e configure no App.

## 3. Variáveis Opcionais de E-mail

Use apenas se o fluxo de redefinição de senha por e-mail for demonstrado em produção.

```text
Email__SmtpHost=smtp.gmail.com
Email__SmtpPort=587
Email__SmtpUser=seu-email@gmail.com
Email__SmtpPassword=sua-senha-de-app-do-gmail
Email__FromAddress=seu-email@gmail.com
Email__FromName=CineTop
Email__UseSsl=true
```

Não coloque senha de Gmail no código nem no GitHub.

## 4. Ordem Recomendada

1. Criar serviço da API.
2. Configurar variáveis da API.
3. Criar volume `/data`.
4. Publicar API.
5. Testar rota `/api/filmes`.
6. Criar serviço do App.
7. Configurar `CineTopApi__BaseUrl`.
8. Publicar App.
9. Testar cadastro, login, catálogo, carrinho e relatório admin.

## 5. Observações

- Não use `localhost` no Railway para comunicação entre App e API.
- Railway define a porta pela variável `PORT`; os Dockerfiles já tratam isso.
- A API cria as tabelas necessárias na inicialização.
- Use credenciais fortes para admin.
- Se a API não iniciar em produção, confira primeiro as variáveis `AdminAccess`.
