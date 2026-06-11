# Sabemi TEC — Processamento de Webhooks de Pagamento

Solução full-stack para receber notificações de pagamento, garantir idempotência, processá-las em background e acompanhar o resultado em um painel administrativo.

## Arquitetura

- **API ASP.NET Core 8**: recebe webhooks e expõe a consulta do painel.
- **PostgreSQL + Entity Framework Core**: mantém o log bruto dos eventos (`payment_events`) e o estado atual dos contratos (`contract_status`).
- **BackgroundService + Channel**: desacopla a resposta HTTP do processamento simulado de 2 segundos e recupera eventos pendentes após reinício.
- **React + TypeScript + Vite**: painel responsivo com atualização automática, filtros e destaque de erros.

## Executar com Docker

Pré-requisito: Docker com Compose.

```bash
docker compose up --build
```

Acessos:

- Dashboard: http://localhost:5173
- Swagger: http://localhost:5136/swagger
- PostgreSQL: `localhost:5432` (`sabemi` / `sabemi`)

As migrations são aplicadas automaticamente na inicialização da API. Em produção, substitua a chave e as credenciais via variáveis de ambiente.

### Testar pelo Swagger

1. Acesse http://localhost:5136/swagger.
2. Clique em **Authorize** e informe `sabemi-dev-key` no campo `ApiKey`.
3. Abra `POST /webhooks/pagamento`, clique em **Try it out** e depois em **Execute**. O corpo já é exibido com um exemplo preenchido.
4. Aguarde aproximadamente 2 segundos e consulte `GET /api/pagamentos` ou abra o dashboard.

O Swagger envia a chave no header `ApiKey`; não adicione o nome do header ao valor, apenas `sabemi-dev-key`.

## Enviar um webhook

```bash
curl -i http://localhost:5136/webhooks/pagamento \
  -H 'Content-Type: application/json' \
  -H 'ApiKey: sabemi-dev-key' \
  -d '{
    "id_transacao": "TX-0001",
    "id_contrato": "CONTRATO-100",
    "valor": 249.90,
    "data_pagamento": "2026-06-11T12:00:00Z",
    "status": "Liquidado"
  }'
```

A API retorna `202 Accepted` assim que persiste e enfileira o evento. Um reenvio com o mesmo `id_transacao` retorna `200 OK` com `duplicado: true`, sem criar outro evento. A garantia também existe no banco por índice único, protegendo contra requisições concorrentes.

Status bancários aceitos nesta simulação: `Pago`, `Liquidado` e `Sucesso`. Dados inválidos são preservados no log bruto e ficam com status de processamento `Erro`, incluindo uma mensagem visível no painel.

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/webhooks/pagamento` | Recebe o JSON com header `ApiKey`. |
| `GET` | `/api/pagamentos` | Lista os 200 eventos mais recentes. |
| `GET` | `/api/pagamentos?status=Erro&id_contrato=123` | Filtra por resultado e contrato. |

## Desenvolvimento sem Docker

Backend (requer .NET SDK 8 e PostgreSQL):

```bash
dotnet restore
dotnet test
dotnet run --project SabemiTec.Api
```

Frontend (Node.js 20+):

```bash
cd frontend
npm install
npm run dev
```

Copie `frontend/.env.example` para `.env` se precisar alterar a URL da API.

## Decisões técnicas

- O payload é persistido como `jsonb` antes de qualquer regra pesada, formando o log bruto/auditável.
- O índice único de `TransactionId` é a fonte final de verdade da idempotência; a consulta prévia apenas evita exceções no caminho comum.
- O endpoint aguarda somente a persistência inicial, não os 2 segundos da regra de negócio.
- O worker é sequencial nesta entrega para tornar a atualização de contratos determinística. A interface de fila permite substituição futura por RabbitMQ, SQS ou Kafka em uma implantação distribuída.
- Eventos pendentes são reenfileirados ao iniciar a aplicação, reduzindo o risco de perda entre persistência e processamento.
