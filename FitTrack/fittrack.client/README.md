# FitTrack.client

Frontend React/Vite da aplicação FitTrack. A interface disponibiliza os fluxos do Cliente e do Personal Trainer implementados pela API.

## Executar

Inicia a API ASP.NET Core e, na pasta `fittrack.client`, executa:

```sh
npm install
npm run dev
```

O servidor Vite encaminha `/api` para o backend configurado pelo projeto ASP.NET. A autenticação usa o endpoint Identity `/api/auth/login` e guarda o token bearer localmente no navegador.

## Contas de demonstração

Em ambiente de desenvolvimento, a API cria estas contas:

- Cliente: `cliente@fittrack.com` / `Cliente#123`
- Personal Trainer: `pt@fittrack.com` / `Trainer#123`

## Funcionalidades e limites da API

- Cliente: consulta treinos públicos e do seu Personal Trainer, regista treinos concluídos, consulta histórico e gere pedidos de inscrição.
- Personal Trainer: cria e remove exercícios e treinos, gere pedidos e consulta histórico dos clientes ativos.
- Os objetivos são guardados apenas no navegador porque ainda não existe endpoint de objetivos.
- O registo com atribuição do perfil Cliente/Personal Trainer e a listagem de Personal Trainers ainda não estão expostos pela API. A página de acesso informa essa limitação.
- As páginas de GestorSistema estão reservadas e vazias, conforme definido para esta entrega.
