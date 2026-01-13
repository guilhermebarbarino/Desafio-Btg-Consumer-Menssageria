# BTG Orders API

API de processamento de pedidos construída em **.NET**, utilizando **mensageria assíncrona com MassTransit + RabbitMQ** e **persistência em MongoDB**.  
O projeto segue boas práticas de arquitetura, separação de responsabilidades, TDD-friendly e está totalmente preparado para execução local via **Docker Compose** e integração com **GitHub Actions**.

---

## 🧱 Arquitetura e Stack

### Tecnologias
- **.NET (ASP.NET Core / .NET 10)**
- **MassTransit**
- **RabbitMQ (Delayed Message Exchange habilitado)**
- **MongoDB**
- **Swagger / OpenAPI**
- **Docker & Docker Compose**
- **GitHub Actions (CI)**

### Visão Geral
- A API expõe endpoints HTTP.
- Eventos de domínio são publicados no RabbitMQ.
- Consumers processam mensagens de forma assíncrona.
- Os dados são persistidos no MongoDB.
- Ambiente local totalmente reproduzível via Docker.

---

## 📂 Estrutura do Projeto

```
src/
 ├── BtgOrders.Api/              # API HTTP (Controllers, Swagger, Program.cs)
 ├── BtgOrders.Application/      # Casos de uso, mensagens e contratos
 ├── BtgOrders.Domain/           # Entidades e regras de negócio
 └── BtgOrders.Infrastructure/   # MongoDB, RabbitMQ, Consumers

tests/
 └── BtgOrders.Tests/            # Testes unitários

docker/
 └── rabbitmq/
     └── Dockerfile              # RabbitMQ com plugin delayed-message

docker-compose.yml
README.md
```

---

## 🚀 Executando o Projeto Localmente

### Pré-requisitos
- Docker
- Docker Compose

### Subindo o ambiente completo

```bash
docker compose up -d --build
```

Serviços iniciados:
- API (.NET)
- RabbitMQ (com plugin delayed-message)
- MongoDB

### Parando o ambiente

```bash
docker compose down
```

Para remover volumes (resetar banco):

```bash
docker compose down -v
```

---

## 🌐 Acessos

### Swagger
```
http://localhost:8080/swagger
```

### RabbitMQ Management
```
http://localhost:15672
```

Credenciais:
- Usuário: `guest`
- Senha: `guest`

### MongoDB
- Host: `localhost`
- Porta: `27017`
- Database: `ordersdb`

---

## ⚙️ Variáveis de Ambiente

### API
```env
ASPNETCORE_URLS=http://+:8080
ASPNETCORE_ENVIRONMENT=Development
```

### MongoDB
```env
Mongo__ConnectionString=mongodb://mongodb:27017
Mongo__Database=ordersdb
Mongo__OrdersCollection=orders
```

### RabbitMQ
```env
Rabbit__Host=rabbitmq
Rabbit__User=guest
Rabbit__Pass=guest
Rabbit__Queue=orders.created
```

---

## 🐇 RabbitMQ – Delayed Message Exchange

Este projeto utiliza o exchange type:

```
x-delayed-message
```

Por isso, o RabbitMQ é executado com o plugin:

```
rabbitmq_delayed_message_exchange
```

### Importante
- O plugin **não vem habilitado por padrão**.
- O projeto utiliza um **Dockerfile customizado** para instalar e habilitar o plugin.
- Sem esse plugin, erros como o abaixo irão ocorrer:

```
PRECONDITION_FAILED - unknown exchange type 'x-delayed-message'
```

---

## 🧪 Testes

### Executar testes localmente

```bash
dotnet test
```

### Executar testes com cobertura

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

---

## 🔄 CI – GitHub Actions

O projeto possui pipeline de CI configurado para:

- Restore
- Build
- Testes unitários

Localização:

```
.github/workflows/ci.yml
```

---

## ⚠️ Erros Comuns

### DuplicateKey no MongoDB

Erro:
```
E11000 duplicate key error collection
```

Causa:
- `_id` fixo ou `ObjectId.Empty`.

Solução:
- Garantir geração correta do `ObjectId` ou chave única por pedido.

---

### Exchange x-delayed-message não encontrado

Erro:
```
unknown exchange type 'x-delayed-message'
```

Solução:
- Garantir que o plugin do RabbitMQ esteja instalado e habilitado.

---

## ✅ Checklist

- [ ] Docker sobe sem erros
- [ ] Swagger acessível
- [ ] RabbitMQ Management acessível
- [ ] Plugin delayed-message ativo
- [ ] Consumers funcionando
- [ ] Testes passando
- [ ] CI verde no GitHub Actions

---

## 📌 Observações Finais

Este projeto foi construído com foco em:
- Arquitetura limpa
- Mensageria resiliente
- Escalabilidade
- Testabilidade
- Ambiente local previsível
