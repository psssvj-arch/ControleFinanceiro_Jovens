# ControleFinanceiro_Jovens
# MoneyTeen

Sistema de controle financeiro para jovens, feito em C# com .NET 10 e MySQL. Permite registrar receitas e despesas, criar orçamentos por categoria e acompanhar metas de economia.

O projeto tem duas versões que usam o mesmo banco de dados: um aplicativo de console e um site em ASP.NET Core Razor Pages.

## O que o sistema faz

- Cadastro de usuário, com validação de nome e e-mail
- Registro de receitas e despesas com descrição, valor, data e categoria
- Categorias padrão: Alimentacao, Transporte, Lazer, Estudos e Outros (podem ser renomeadas)
- Orçamento mensal por categoria, com o percentual já gasto e aviso quando o limite é ultrapassado
- Metas de economia com valor desejado e prazo, aceitando depósitos e mostrando o progresso
- Resumo do dinheiro (receitas, despesas e saldo) e relatório com o histórico de transações
- Edição de usuário, transações, categorias, metas e orçamentos

## Tecnologias

- .NET 10 (C#)
- Entity Framework Core 9 com migrations
- MySQL, usando o provider Pomelo.EntityFrameworkCore.MySql
- ASP.NET Core Razor Pages (versão web)

## Estrutura do repositório

```
ControleFinanceiro_Jovens/
├── MoneyTeen/            app de console e camada de dados
│   ├── Data/             AppDbContext (EF Core e conexão com o MySQL)
│   ├── models/           Usuario, Categoria, Transacao, Orcamento e Meta
│   ├── Migrations/
│   └── Program.cs        menu do app de console
├── MoneyTeen.Web/        site com Razor Pages
│   ├── pages/            Index, Usuarios, Categorias, Transacoes,
│   │                     Orcamentos, Metas e Relatorios
│   ├── wwwroot/
│   └── Program.cs
├── LICENSE
└── README.md
```

O MoneyTeen.Web referencia o projeto MoneyTeen e reaproveita os models e o AppDbContext.

## Como executar

Você vai precisar do .NET SDK 10 e de um servidor MySQL rodando.

Clone o repositório:

```bash
git clone https://github.com/psssvj-arch/ControleFinanceiro_Jovens.git
cd ControleFinanceiro_Jovens
```

A conexão com o banco é lida da variável de ambiente `MONEYTEEN_DB`. Defina com os dados do seu MySQL.

Linux ou macOS:

```bash
export MONEYTEEN_DB="Server=localhost;Port=3306;Database=MoneyTeen;User=SEU_USUARIO;Password=SUA_SENHA;"
```

Windows (PowerShell):

```powershell
$env:MONEYTEEN_DB = "Server=localhost;Port=3306;Database=MoneyTeen;User=SEU_USUARIO;Password=SUA_SENHA;"
```

Para rodar o app de console:

```bash
dotnet run --project MoneyTeen
```

Na primeira vez, ele aplica as migrations (cria o banco e as tabelas), cadastra as categorias padrão e pede os dados do usuário.

Para rodar o site:

```bash
dotnet run --project MoneyTeen.Web
```

Depois é só abrir o endereço que aparece no terminal. Rode o app de console pelo menos uma vez antes, para o banco e as categorias já existirem.

## Migrations

Para criar uma migration depois de mudar os models:

```bash
dotnet ef migrations add NomeDaMigration --project MoneyTeen
```

Para aplicar no banco manualmente:

```bash
dotnet ef database update --project MoneyTeen
```

## Integrantes

- Pedro dos Santos
- Caio Adada

## Licença

Distribuído sob a licença CC0 1.0 Universal. Veja o arquivo LICENSE.
