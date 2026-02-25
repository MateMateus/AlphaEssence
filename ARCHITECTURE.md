# 🏗️ Arquitetura do AlphaEssence (Web-API Decoupled)

A arquitetura do **AlphaEssence** segue os princípios da **Clean Architecture** e **DDD**, operando em um modelo distribuído onde a API é a única detentora da persistência e do domínio.

---

## 🏛️ Camadas do Sistema

### 1. 🧬 Core (AlphaEssence.Domain)
- **Entidades**: POCOs puras (`Produto.cs`, `Categoria.cs`).
- **Regras**: Lógica intrínseca de negócio.
- **Isolamento**: Referenciado apenas por `Application` e `Infrastructure`. **Proibido no Web**.

### 2. 🧠 Aplicação (AlphaEssence.Application)
- **Abstrações**: Interfaces, DTOs e Casos de Uso.
- **Contratos**: Única camada de referência permitida para o projeto `Web`.

### 3. 💾 Infraestrutura (AlphaEssence.Infrastructure)
- **Detalhes técnicos**: EF Core, Identity, Migrations.
- **Acesso**: Restrito à `AlphaEssence.Api`.

---

## 🌐 Regras de Desacoplamento por Etapa

### 🎯 Estado Alvo (Etapa 3+)
O projeto **AlphaEssence.Web** deve ser um cliente agnóstico de banco de dados.
- **Referência**: Referencia **apenas** `AlphaEssence.Application`.
- **Proibição**: NUNCA referenciar `Infrastructure` ou `Domain`.
- **Proibição**: NUNCA usar pacotes do Entity Framework.

### 🌓 Modo Híbrido (Etapa 1 e 2) - EXCEÇÃO TEMPORÁRIA
Durante a transição, o projeto `Web` pode manter acesso ao `Infrastructure` **apenas** para módulos ainda não migrados.
- **Uso Permitido**: Apenas para `Identity` (Etapa 1) e `Pedidos` (Etapa 1 e 2).
- **Consumo**: Novos módulos (Produtos/Catálogo) **devem** ser via `IApiClient` mesmo com o banco disponível.

---

## 🔐 Padrão de Autenticação

1. **Login**: O Web chama `POST /api/auth/login` (API).
2. **Persistence**: JWT armazenado em **Cookie seguro** (`HttpOnly`, `Secure`).
3. **ApiClient**: Injeta o Header `Authorization: Bearer <token>` automaticamente.
4. **Autorização**: Policies validam Claims do Cookie/JWT sem consultar o banco.

---

## 📡 Padronização de Endpoints (Produtos)

- **Dados**: JSON via `POST`/`PUT`.
- **Mídia**: `POST /api/produtos/{id}/imagem` (Multipart/form-data).

---

## 🔄 Cronograma de Transição

| Etapa | Módulo Migrado | Dependências Web | Status |
| :--- | :--- | :--- | :--- |
| **Etapa 1** | Produtos | `Application` + `Infra (Legacy)` | [/] Em Progresso |
| **Etapa 2** | Identidade | `Application` + `Infra (Pedidos)` | [ ] Planejado |
| **Etapa 3** | Completo | `Application` apenas | [ ] Planejado |

> [!WARNING]
> Qualquer nova funcionalidade no projeto Web que utilize `DbContext` ou Repositórios diretos fora da lista de exceção será considerada **Dívida Técnica Grave**.
