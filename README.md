# API de Cadastro de Usuários

Atividade desenvolvida para disciplina de Tecnologias para Análise e Desenvolvimento de Sistemas - PUC Minas

## Descrição
Este projeto consiste no desenvolvimento de uma API REST em C# para cadastro de usuários, utilizando o padrão MVC e integração com banco de dados MongoDB. A API permite realizar operações completas de CRUD (Create, Read, Update, Delete).

## Tecnologias Utilizadas
- C#
- ASP.NET Core Web API
- MongoDB
- MongoDB.Driver
- Swagger (Swashbuckle.AspNetCore)

## Funcionalidades
A API disponibiliza as seguintes operações:

- Criar usuário (POST)
- Listar todos os usuários (GET)
- Buscar usuário por e-mail (GET)
- Atualizar usuário (PUT)
- Remover usuário (DELETE)

## Estrutura do Projeto
- Controllers: Responsáveis pelas rotas e controle das requisições HTTP
- Models: Representação das entidades da aplicação
- Services: Camada de acesso ao banco de dados
- appsettings.json: Configurações da conexão com o MongoDB

## Estrutura do Usuário
Os dados armazenados para cada usuário são:

- Nome
- E-mail
- Senha
- Código de Pessoa
- Lembrete de Senha
- Idade
- Sexo

O identificador (Id) é gerado automaticamente pelo MongoDB.

## Banco de Dados
Foi utilizado o MongoDB como banco de dados NoSQL. A conexão é configurada no arquivo `appsettings.json`, contendo:

- ConnectionString
- DatabaseName
- CollectionName

## Testes
Os testes foram realizados utilizando o Swagger, permitindo validar todas as rotas da API.

Foram realizados testes com, no mínimo, dois registros para cada operação:
- Inserção de dados
- Consulta geral
- Consulta por e-mail
- Atualização
- Exclusão
