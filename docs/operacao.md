# Operação do CineTop

## Objetivo Operacional

Manter o fluxo de compra de ingressos funcionando com estabilidade, evitando vendas acima da capacidade, assentos duplicados, falhas de cupom e perda de dados em deploy.

## Matriz de Riscos

| Risco | Probabilidade | Impacto | Nível | Mitigação | Gatilho |
| --- | --- | --- | --- | --- | --- |
| Venda acima da capacidade da sala | Média | Alto | Alto | Validar soma de ingressos antes da reserva | Total vendido próximo da capacidade |
| Assento vendido duas vezes | Média | Alto | Alto | Consultar assentos ocupados e bloquear duplicidade | Assento já existe em reserva |
| CPF comprando acima do limite | Média | Médio | Médio | Limitar a 7 ingressos por CPF/filme | Soma anterior + nova quantidade > 7 |
| Cupom inválido bloqueando compra sem cupom | Baixa | Médio | Médio | Permitir checkout com cupom vazio | Campo de cupom vazio |
| Cupom aplicado incorretamente | Média | Alto | Alto | Validar código, valor mínimo e porcentagem | Cupom informado no carrinho |
| CPF ou e-mail duplicado | Média | Médio | Médio | Validar antes do insert | Cadastro com dados existentes |
| Falha de login administrativo | Baixa | Alto | Médio | Configurar variáveis `AdminAccess` | Admin não consegue entrar |
| Token administrativo exposto | Baixa | Alto | Alto | Usar variável de ambiente e não versionar segredos | Token aparece no código/Git |
| Perda de banco no Railway | Média | Alto | Alto | Usar volume montado em `/data` | Redeploy/restart sem volume |
| App apontando para API errada | Média | Alto | Alto | Configurar `CineTopApi__BaseUrl` com URL pública | Erros de chamada no App |
| SMTP ausente para redefinição de senha | Média | Baixo | Baixo | Documentar variáveis de e-mail | Recurso de reset usado em produção |
| OneDrive travando build/Git | Média | Médio | Médio | Usar cópia fora do OneDrive para push/deploy | Erros de lock/permissão |

## Métrica Operacional

Métrica principal:

```text
(compras concluídas com sucesso / tentativas de compra) * 100
```

Fonte:

- respostas de `POST /api/reservas`;
- registros persistidos na tabela `Reservas`;
- erros retornados por validação de assento, cupom, capacidade e limite.

Frequência:

- antes de apresentação;
- após mudanças em carrinho, cupons, reservas ou filmes;
- antes de deploy no Railway.

## SLO

Meta:

```text
95% das compras válidas devem ser concluídas com sucesso em uma janela de 7 dias.
```

## Política de Error Budget

Se a taxa cair abaixo do SLO:

- pausar melhorias visuais;
- priorizar erros de compra, cupom, capacidade e assento;
- rodar testes automatizados;
- validar API e App localmente;
- revisar variáveis de ambiente se o erro for em produção.

## Checklist Antes de Apresentar

- API inicia em `http://localhost:5248`.
- App inicia em `http://localhost:5075`.
- Cadastro de cliente funciona.
- Login de cliente funciona.
- Login admin funciona.
- Filme pode ser cadastrado.
- Imagem pode ser selecionada do computador.
- Gênero e cidade podem ser gerenciados.
- Carrinho finaliza sem cupom.
- Carrinho finaliza com cupom válido.
- Assento ocupado fica bloqueado.
- Relatório de vendas abre.
- Testes passam com `dotnet test`.

## Checklist Railway

- API publicada com `Dockerfile.api`.
- App publicado com `Dockerfile.app`.
- Volume configurado em `/data`.
- `Database__Path=/data/CineTop.db`.
- `CineTopApi__BaseUrl` aponta para a URL pública da API.
- `AdminAccess__Login`, `AdminAccess__Password` e `AdminAccess__Token` configurados.
- Nenhum segredo real está no repositório.
