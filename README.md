# 💰 MoneyMonth

**MoneyMonth** é uma aplicação web moderna e minimalista para controle de finanças pessoais, desenvolvida com a robusta stack **.NET 8 (C#)** e interface estilizada com **Tailwind CSS**. A plataforma permite gerenciar contas, criar categorias personalizadas e registrar transações diárias de entrada e saída.

---

## 🚀 Funcionalidades

* **Dashboard Visual:** Um painel de controle interativo com resumo de receitas, despesas, saldo total e um gráfico dinâmico (via Chart.js) das transações mais recentes.
* **Gestão de Contas:** Cadastro e acompanhamento de saldo de múltiplas contas (Ex: Carteira, Banco Nubank, Poupança).
* **Categorias Personalizadas:** Crie suas próprias categorias de gasto (com seleção de cor hexadecimal) para facilitar a visualização no gráfico.
* **Controle de Transações:** Registre rapidamente entradas (receitas) ou saídas (despesas) associando-as diretamente a uma conta e uma categoria. Os saldos são atualizados instantaneamente.
* **Autenticação:** Sistema de registro e login de usuários construído nativamente com *ASP.NET Core Identity*.

---

## 🛠️ Tecnologias Utilizadas

**Backend & Arquitetura**
* **.NET 8.0 SDK** - Framework de alto desempenho da Microsoft.
* **C# 12** - Linguagem fortemente tipada e orientada a objetos.
* **Domain-Driven Design (DDD)** - Arquitetura de software dividida em camadas lógicas para escalabilidade (Domain, Application, Infrastructure, Web).
* **Entity Framework Core (EF Core)** - ORM para o gerenciamento de banco de dados.
* **PostgreSQL** - Banco de dados relacional (via Docker).

**Frontend & Design**
* **ASP.NET Core MVC & Razor Pages** - Para o controle das visualizações e rotas.
* **Tailwind CSS** - Framework CSS utilitário para design rápido, responsivo e estiloso (Estilo "Glassmorphism" moderno com fundos escuros e bordas de vidro).
* **Chart.js** - Biblioteca de gráficos em Javascript.

---

## ⚙️ Como Executar o Projeto Localmente

### Pré-requisitos
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* [Docker Desktop](https://www.docker.com/products/docker-desktop) (para rodar o banco de dados)
* [Node.js](https://nodejs.org/) (opcional, apenas para compilar o Tailwind CSS manualmente caso modifique o design)

### Passo a Passo

1. **Clone o repositório:**
   ```bash
   git clone https://github.com/SEU-USUARIO/MoneyMonth.git
   cd MoneyMonth
   ```

2. **Inicie o Banco de Dados:**
   Certifique-se que o Docker está aberto e rodando no seu computador, e na raiz do projeto digite:
   ```bash
   docker-compose up -d
   ```

3. **Restaurar Dependências e Atualizar o Banco:**
   O Entity Framework Core aplicará as tabelas do banco de dados automaticamente.
   ```bash
   cd MoneyMonth.Web
   dotnet restore
   dotnet ef database update --project ../MoneyMonth.Infrastructure --startup-project .
   ```

4. **Rodar a Aplicação:**
   ```bash
   dotnet watch
   ```
   *Caso você modifique estilos no HTML e o Tailwind não pegar, você também pode compilar rodando `npm run build:css` dentro da pasta `MoneyMonth.Web`.*

5. **Acesso Teste Padrão**
   Ao rodar a aplicação, um usuário padrão é "semeado" no banco de dados. 
   - **Login:** `admin@moneymonth.com`
   - **Senha:** `Admin123!`

---

## 📂 Estrutura do Projeto (Arquitetura em Camadas)

* `MoneyMonth.Domain`: Contém as Entidades (Models) e as Interfaces do Repositório. É o coração do negócio.
* `MoneyMonth.Application`: Responsável por orquestrar os casos de uso usando Serviços e DTOs.
* `MoneyMonth.Infrastructure`: Configuração do banco de dados (`AppDbContext`) e a implementação real dos repositórios via EF Core.
* `MoneyMonth.Web`: A camada de apresentação (Controllers, Views Razor, Javascript, Tailwind).

---

Feito com ☕ e .NET.
