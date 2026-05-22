# Deploy do CineTop no Railway

Este projeto deve ser publicado como dois serviços no Railway:

1. `CineTop.API`
2. `CineTop.App`

## Serviço da API

Configure o serviço da API usando o arquivo:

```text
Dockerfile.api
```

Variáveis de ambiente necessárias:

```text
ASPNETCORE_ENVIRONMENT=Production
AdminAccess__Token=troque-por-um-token-grande-e-secreto
AdminAccess__Login=troque-o-login-do-admin
AdminAccess__Password=troque-a-senha-do-admin
Database__Path=/data/CineTop.db
```

Para manter o banco SQLite salvo depois de reiniciar ou publicar novamente, adicione um Volume no Railway montado em:

```text
/data
```

Variáveis opcionais para envio de e-mail, caso o fluxo de redefinição de senha volte a ser usado:

```text
Email__SmtpHost=smtp.gmail.com
Email__SmtpPort=587
Email__SmtpUser=seu-email@gmail.com
Email__SmtpPassword=sua-senha-de-app-do-gmail
Email__FromAddress=seu-email@gmail.com
Email__FromName=CineTop
Email__UseSsl=true
```

## Serviço do App

Configure o serviço do App usando o arquivo:

```text
Dockerfile.app
```

Variáveis de ambiente necessárias:

```text
ASPNETCORE_ENVIRONMENT=Production
CineTopApi__BaseUrl=https://URL-DA-SUA-API-NO-RAILWAY/
```

Depois que a API estiver publicada, copie a URL dela e coloque em `CineTopApi__BaseUrl`.

## Observações importantes

- Não use `localhost` no Railway para conectar App e API.
- O Railway define a porta automaticamente pela variável `PORT`; os Dockerfiles já estão preparados para isso.
- O banco SQLite funciona no Railway se o Volume estiver configurado em `/data`.
- Sem Volume, os dados cadastrados podem ser perdidos em redeploy ou reinício.
- Não coloque senha do Gmail, token de admin ou senha do admin direto no código.
