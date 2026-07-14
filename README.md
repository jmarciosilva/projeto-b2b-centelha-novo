# Projeto Substituicao do Centelha

Sistema web corporativo para substituir a plataforma Centelha, atuando como hub comercial B2B multimarca do Grupo Aste. A solucao centraliza catalogos, pedidos, campanhas, usuarios, regras comerciais e integracoes com o ERP SIGE, preservando a individualidade operacional de cada marca.

## Visao Geral

O sistema sera uma plataforma 100% web, acessivel pelo navegador, sem instalacao local. Representantes comerciais, equipes internas, lojas fisicas, e-commerce e administradores utilizarao uma unica plataforma para operar os fluxos comerciais do Grupo Aste.

O objetivo principal e oferecer mais controle operacional, padronizacao de processos, reducao de atividades manuais, confiabilidade das informacoes e maior capacidade de escala para novas marcas e canais.

## Papel do Sistema

O novo sistema sera o front-end comercial especializado do Grupo Aste.

Ele sera responsavel por:

- Operacao comercial B2B.
- Geracao e acompanhamento de pedidos de atacado.
- Organizacao de catalogos por marca.
- Parametrizacao de usuarios, perfis, acessos e funcionalidades.
- Apoio ao abastecimento de lojas fisicas.
- Apoio ao abastecimento do e-commerce.
- Aplicacao de campanhas e regras comerciais.
- Integracao automatica com o ERP SIGE.

O ERP SIGE continuara sendo o sistema oficial para gestao corporativa, incluindo financeiro, fiscal, contabilidade, estoque e processamento oficial dos pedidos.

## Capacidades Centrais

1. Plataforma B2B para pedidos de atacado.
2. Abastecimento de lojas fisicas.
3. Abastecimento do e-commerce.
4. Integracao total com o ERP SIGE via API.

## Conceito Multimarca

A plataforma deve operar como um hub comercial multimarca. Todas as marcas do Grupo Aste compartilham a mesma infraestrutura, mas preservam seus proprios dados, usuarios, catalogos, campanhas e regras comerciais.

Exemplos de marcas atendidas:

- Diesel
- Hoka
- JanSport
- Kipling
- Original Penguin
- Reebok
- UGG
- Outras marcas do portfolio Grupo Aste

O usuario acessara o sistema com login unico. Ao entrar, visualizara somente as marcas para as quais possui permissao. Um representante que atende Kipling, Diesel e JanSport, por exemplo, acessara os cards dessas marcas no mesmo ambiente, sem precisar alternar contas.

## Pilares Estrategicos

### Integracao

Conectar pessoas, sistemas, processos, marcas, canais de venda e informacoes em uma unica plataforma corporativa.

### Eficiencia

Automatizar atividades operacionais, reduzir retrabalho e aumentar a produtividade dos usuarios.

### Controle

Centralizar informacoes comerciais, permitir rastreabilidade, auditoria, padronizacao e gestao de acessos.

### Resultados

Transformar operacoes comerciais em informacoes estrategicas para apoiar decisoes de gestao.

## Stack Tecnica

### Backend

- .NET
- C#
- ASP.NET Core Web API
- Entity Framework Core
- Autenticacao e autorizacao baseada em usuarios, perfis e permissoes

### Banco de Dados

- Microsoft SQL Server
- Modelagem relacional
- Controle de dados por marca, usuario, perfil e permissao

### Frontend

- Angular
- TypeScript
- Interface web responsiva
- Consumo de APIs REST do backend

### Ferramenta de Desenvolvimento

- Visual Studio Code para backend e frontend

## Parametrizacao do Sistema

Todas as funcionalidades devem ser planejadas para funcionar de forma parametrizavel. O painel administrativo deve permitir que administradores configurem usuarios, perfis, acessos, marcas, regras e funcionalidades sem depender de alteracao direta no codigo.

Na primeira fase, a parametrizacao estara concentrada principalmente em:

- Cadastro de usuarios.
- Definicao de tipo de usuario.
- Definicao de situacao do usuario.
- Vinculo do usuario com marcas.
- Controle de permissoes e acessos.

## Tipos de Usuario

Na fase inicial, o cadastro de usuarios deve contemplar os seguintes tipos:

- Admin
- BackOffice
- Cliente
- Coordenador
- Gerente
- Representante

## Cadastro Inicial de Usuario

Campos previstos para a primeira fase:

- Nome
- Email
- Telefone celular
- Tipo de usuario
- Situacao do usuario

Situacoes permitidas:

- Ativo
- Inativo

## Integracao com ERP SIGE

A integracao com o ERP SIGE sera feita por API. O novo sistema deve enviar e receber dados conforme os contratos de integracao definidos com o ERP.

Fluxos esperados:

- Envio de pedidos estruturados para o SIGE.
- Consulta ou sincronizacao de produtos.
- Consulta ou sincronizacao de estoque.
- Consulta ou sincronizacao de clientes.
- Consulta ou sincronizacao de condicoes comerciais.
- Retorno de status de processamento dos pedidos.

Os contratos de API, autenticacao, formatos de payload, regras de erro e rotinas de retentativa devem ser detalhados durante a etapa de arquitetura e integracao.

## Estrutura Sugerida do Repositorio

```text
PROJETO_CENTELHA/
  backend/
    src/
    tests/
  frontend/
    src/
  database/
    migrations/
    scripts/
  docs/
    arquitetura.md
    integracao-sige.md
    regras-de-negocio.md
  README.md
  ROADMAP.md
```

## Backend Inicial

O backend ja foi iniciado em .NET 8 com ASP.NET Core Web API, usando padrao MVC com controllers, models, DTOs e services.

Estrutura atual:

```text
backend/
  Centelha.Backend.sln
  src/
    Centelha.Api/
      Controllers/
      Dtos/
      Models/
      Services/
  tests/
    Centelha.Api.Tests/
```

O cadastro de usuarios ja esta usando persistencia em Microsoft SQL Server local com Entity Framework Core. A camada de servico foi criada por interface para manter o codigo testavel e facilitar evolucoes futuras.

Banco local configurado:

- Servidor: `FNVL6L3\SQLEXPRESS`
- Autenticacao: Windows Authentication
- Banco: `CentelhaDev`

Tabelas iniciais:

- `Usuarios`
- `__EFMigrationsHistory`

### Executar o Backend

```bash
dotnet run --project backend/src/Centelha.Api/Centelha.Api.csproj
```

URLs locais:

- API HTTP: `http://localhost:5003`
- API HTTPS: `https://localhost:7152`
- Swagger: `http://localhost:5003/swagger`

### Executar os Testes

```bash
dotnet test backend/Centelha.Backend.sln
```

### Banco de Dados Local

Criar o banco manualmente, caso necessario:

```bash
sqlcmd -S "FNVL6L3\SQLEXPRESS" -E -Q "IF DB_ID('CentelhaDev') IS NULL CREATE DATABASE CentelhaDev;"
```

Aplicar migrations do Entity Framework Core:

```bash
dotnet tool restore
dotnet tool run dotnet-ef database update --project backend/src/Centelha.Api/Centelha.Api.csproj --startup-project backend/src/Centelha.Api/Centelha.Api.csproj
```

Criar uma nova migration:

```bash
dotnet tool run dotnet-ef migrations add NomeDaMigration --project backend/src/Centelha.Api/Centelha.Api.csproj --startup-project backend/src/Centelha.Api/Centelha.Api.csproj --output-dir Data/Migrations
```

Conferir tabelas pelo terminal:

```bash
sqlcmd -S "FNVL6L3\SQLEXPRESS" -E -d "CentelhaDev" -Q "SELECT TABLE_SCHEMA, TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_NAME;"
```

### Endpoints de Usuarios

Listar usuarios:

```http
GET http://localhost:5003/api/usuarios
```

Obter usuario por ID:

```http
GET http://localhost:5003/api/usuarios/{id}
```

Criar usuario:

```http
POST http://localhost:5003/api/usuarios
Content-Type: application/json

{
  "nome": "Jose Silva",
  "email": "jose.silva@grupoaste.com.br",
  "telefoneCelular": "11999999999",
  "tipoUsuario": 1,
  "situacao": 1
}
```

Atualizar usuario:

```http
PUT http://localhost:5003/api/usuarios/{id}
Content-Type: application/json

{
  "nome": "Jose Silva",
  "email": "jose.silva@grupoaste.com.br",
  "telefoneCelular": "11999999999",
  "tipoUsuario": 6,
  "situacao": 1
}
```

Atualizar situacao do usuario:

```http
PATCH http://localhost:5003/api/usuarios/{id}/situacao
Content-Type: application/json

{
  "situacao": 2
}
```

Valores de `tipoUsuario`:

- `1`: Admin
- `2`: BackOffice
- `3`: Cliente
- `4`: Coordenador
- `5`: Gerente
- `6`: Representante

Valores de `situacao`:

- `1`: Ativo
- `2`: Inativo

## Frontend Inicial

O frontend Angular foi criado em `frontend/` com uma primeira tela administrativa para cadastro, listagem, edicao e ativacao/inativacao de usuarios.

Funcionalidades iniciais:

- Listagem de usuarios cadastrados no SQL Server.
- Cadastro de usuario.
- Edicao de usuario.
- Ativacao e inativacao de usuario.
- Busca por nome, email ou tipo de usuario.
- Indicadores de total, ativos, inativos e representantes.
- Status visual da conexao com a API.

Executar o frontend:

```bash
cd frontend
npm start
```

URL local:

```text
http://localhost:4200
```

Compilar o frontend:

```bash
cd frontend
npm run build
```

Executar testes do frontend:

```bash
cd frontend
npx ng test --watch=false --browsers=ChromeHeadless
```

Para funcionar corretamente, mantenha o backend rodando em:

```text
http://localhost:5003
```

## Primeiros Modulos Previos

- Autenticacao e login.
- Gestao de usuarios.
- Gestao de perfis e permissoes.
- Gestao de marcas.
- Vinculo entre usuarios e marcas.
- Catalogo de produtos por marca.
- Pedidos B2B.
- Integracao inicial com SIGE.
- Painel administrativo.

## Como Iniciar o Desenvolvimento

1. Definir arquitetura inicial da solucao.
2. Criar solution .NET para o backend.
3. Criar projeto Angular para o frontend.
4. Criar banco SQL Server de desenvolvimento.
5. Modelar as primeiras entidades.
6. Implementar autenticacao.
7. Implementar cadastro de usuarios.
8. Implementar controle de acesso por tipo de usuario e permissao.
9. Preparar documentacao da API.
10. Iniciar desenho tecnico da integracao com o SIGE.

## Status

Projeto em fase inicial de planejamento e estruturacao tecnica.
