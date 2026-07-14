# Roadmap de Desenvolvimento

Este roadmap organiza a construcao do novo sistema que substituira o Centelha. A proposta e iniciar com uma base solida de arquitetura, seguranca, parametrizacao e gestao de usuarios, evoluindo depois para catalogos, pedidos, abastecimento e integracao completa com o ERP SIGE.

## Fase 0 - Alinhamento e Fundacao

Objetivo: transformar a visao do produto em uma base tecnica clara para inicio do desenvolvimento.

Entregas:

- Definicao do escopo inicial do MVP.
- Definicao da arquitetura backend, frontend e banco de dados.
- Definicao dos ambientes: desenvolvimento, homologacao e producao.
- Definicao do padrao de versionamento do codigo.
- Definicao da estrutura inicial do repositorio.
- Definicao dos padroes de API REST.
- Levantamento inicial dos contratos de integracao com o ERP SIGE.
- Definicao dos criterios de seguranca, autenticacao e autorizacao.

Resultado esperado:

- Time apto a iniciar o desenvolvimento com stack, arquitetura e responsabilidades bem definidas.

## Fase 1 - Estrutura Tecnica Inicial

Objetivo: criar a base executavel do sistema.

Entregas backend:

- Criacao da solution .NET.
- Criacao do projeto ASP.NET Core Web API.
- Configuracao de Entity Framework Core.
- Configuracao de conexao com Microsoft SQL Server.
- Estrutura inicial de camadas.
- Configuracao de logs.
- Configuracao de tratamento padronizado de erros.
- Configuracao de documentacao da API.

Entregas frontend:

- Criacao do projeto Angular.
- Configuracao de rotas.
- Configuracao de layout base.
- Configuracao de servicos HTTP.
- Configuracao de interceptadores para autenticacao e erros.
- Tela inicial de login.

Entregas banco:

- Criacao do banco de desenvolvimento.
- Criacao das primeiras migrations.
- Scripts iniciais para dados basicos.

Resultado esperado:

- Backend, frontend e banco executando localmente no Visual Studio Code.

## Fase 2 - Autenticacao, Usuarios e Parametrizacao

Objetivo: implementar a primeira base administrativa do sistema.

Entregas:

- Login de usuario.
- Logout.
- Protecao de rotas no Angular.
- Protecao de endpoints no backend.
- Cadastro de usuario.
- Edicao de usuario.
- Listagem de usuarios.
- Ativacao e inativacao de usuarios.
- Cadastro de tipos de usuario:
  - Admin
  - BackOffice
  - Cliente
  - Coordenador
  - Gerente
  - Representante
- Cadastro de situacao do usuario:
  - Ativo
  - Inativo
- Modelo inicial de permissoes.
- Painel administrativo inicial.
- Controle de acesso por perfil ou permissao.

Campos do cadastro de usuario:

- Nome
- Email
- Telefone celular
- Tipo de usuario
- Situacao do usuario

Resultado esperado:

- Administrador consegue cadastrar usuarios e controlar seus acessos iniciais.

## Fase 3 - Gestao Multimarca

Objetivo: permitir que o sistema opere como hub comercial multimarca.

Entregas:

- Cadastro de marcas.
- Edicao de marcas.
- Ativacao e inativacao de marcas.
- Vinculo de usuarios com marcas.
- Definicao de quais marcas cada usuario pode acessar.
- Tela de selecao de marcas por cards.
- Controle de contexto da marca selecionada.
- Isolamento logico dos dados por marca.

Resultado esperado:

- Usuario acessa o sistema uma unica vez e visualiza apenas as marcas vinculadas ao seu perfil.

## Fase 4 - Catalogo Comercial

Objetivo: iniciar a experiencia comercial por marca.

Entregas:

- Cadastro ou sincronizacao de produtos.
- Organizacao de produtos por marca.
- Consulta de produtos.
- Filtros por categoria, linha, colecao ou atributos comerciais.
- Visualizacao de detalhes do produto.
- Preparacao para exibicao de preco, estoque e condicoes comerciais.
- Estrutura para campanhas comerciais por marca.

Resultado esperado:

- Representantes e equipes internas conseguem consultar catalogos por marca de forma centralizada.

## Fase 5 - Clientes e Relacionamento Comercial

Objetivo: estruturar a base de clientes de atacado e sua relacao com representantes.

Entregas:

- Cadastro ou sincronizacao de clientes.
- Consulta de clientes.
- Vinculo de clientes com representantes.
- Controle de clientes por marca.
- Visualizacao de dados comerciais do cliente.
- Regras iniciais de permissao para acesso a clientes.

Resultado esperado:

- Representantes visualizam apenas os clientes permitidos e conseguem iniciar operacoes comerciais com eles.

## Fase 6 - Pedidos B2B

Objetivo: implementar o fluxo principal de venda de atacado.

Entregas:

- Criacao de pedido.
- Selecao de marca.
- Selecao de cliente.
- Inclusao de produtos no pedido.
- Validacao de quantidades.
- Validacao de regras comerciais.
- Resumo do pedido.
- Status do pedido.
- Historico de pedidos.
- Preparacao do pedido para envio ao ERP SIGE.

Resultado esperado:

- Representantes conseguem montar pedidos estruturados e rastreaveis dentro da plataforma.

## Fase 7 - Integracao Inicial com ERP SIGE

Objetivo: conectar o novo sistema ao ERP SIGE por API.

Entregas:

- Definicao dos contratos de API com o SIGE.
- Autenticacao com a API do SIGE.
- Envio de pedidos para o SIGE.
- Recebimento de retorno de processamento.
- Registro de logs de integracao.
- Tratamento de erros de integracao.
- Estrutura de retentativas.
- Monitoramento basico dos eventos integrados.

Resultado esperado:

- Pedido gerado no sistema e enviado automaticamente ao ERP SIGE.

## Fase 8 - Abastecimento de Lojas Fisicas

Objetivo: apoiar o fluxo de abastecimento das lojas fisicas.

Entregas:

- Definicao do fluxo operacional de abastecimento.
- Cadastro ou sincronizacao de lojas.
- Consulta de necessidade de abastecimento.
- Geracao de solicitacoes ou pedidos de abastecimento.
- Integracao com SIGE para processamento.
- Acompanhamento de status.

Resultado esperado:

- Equipes internas conseguem operar abastecimento de lojas dentro do mesmo hub comercial.

## Fase 9 - Abastecimento do E-commerce

Objetivo: apoiar o fluxo de abastecimento do canal digital.

Entregas:

- Definicao do fluxo operacional do e-commerce.
- Consulta de produtos destinados ao canal digital.
- Geracao de solicitacoes de abastecimento.
- Integracao com SIGE.
- Acompanhamento de status.

Resultado esperado:

- Operacao do e-commerce passa a ser atendida por fluxo padronizado e integrado.

## Fase 10 - Campanhas, Regras Comerciais e Condicoes

Objetivo: aumentar a capacidade comercial e a parametrizacao por marca.

Entregas:

- Cadastro de campanhas comerciais.
- Regras comerciais por marca.
- Regras por cliente, representante ou tipo de usuario.
- Condicoes comerciais.
- Parametros de desconto.
- Parametros de pedido minimo.
- Parametros de validade da campanha.

Resultado esperado:

- Administradores conseguem configurar regras comerciais sem alteracao de codigo.

## Fase 11 - Auditoria, Controle e Indicadores

Objetivo: ampliar rastreabilidade e gestao operacional.

Entregas:

- Auditoria de acoes de usuarios.
- Historico de alteracoes.
- Logs administrativos.
- Indicadores de pedidos.
- Indicadores de integracao.
- Indicadores por marca, cliente e representante.
- Painel gerencial inicial.

Resultado esperado:

- Gestao possui visibilidade operacional e rastreabilidade das principais acoes do sistema.

## Fase 12 - Homologacao e Go-live

Objetivo: preparar a entrada em producao.

Entregas:

- Testes funcionais.
- Testes de permissao.
- Testes de integracao com SIGE.
- Testes de carga basicos.
- Ajustes de performance.
- Homologacao com usuarios-chave.
- Plano de migracao.
- Plano de treinamento.
- Plano de suporte inicial.
- Publicacao em producao.

Resultado esperado:

- Sistema pronto para substituir gradualmente a plataforma Centelha.

## MVP Recomendado

Para iniciar com foco e reduzir risco, o primeiro MVP deve contemplar:

- Backend .NET executando.
- Frontend Angular executando.
- Banco SQL Server configurado.
- Login.
- Cadastro de usuarios.
- Tipos de usuario.
- Situacao ativo ou inativo.
- Controle inicial de permissoes.
- Cadastro de marcas.
- Vinculo de usuarios com marcas.
- Tela de cards das marcas permitidas.
- Estrutura inicial para integracao com SIGE.

## Riscos e Pontos de Atencao

- Falta de definicao dos contratos reais da API do SIGE.
- Complexidade das regras comerciais por marca.
- Necessidade de isolamento seguro de dados entre marcas.
- Diferencas operacionais entre atacado, lojas fisicas e e-commerce.
- Qualidade e origem dos dados de produtos, clientes, estoque e precos.
- Definicao clara de perfis, permissoes e responsabilidades.
- Estrategia de migracao dos dados do Centelha atual.

## Proximos Passos Imediatos

1. Validar este roadmap com os responsaveis do projeto.
2. Definir o escopo fechado do MVP.
3. Criar a estrutura inicial do backend em .NET.
4. Criar a estrutura inicial do frontend em Angular.
5. Definir modelo inicial do banco SQL Server.
6. Levantar documentacao tecnica da API do SIGE.
7. Definir padrao de autenticacao e autorizacao.
8. Iniciar implementacao do cadastro de usuarios.
