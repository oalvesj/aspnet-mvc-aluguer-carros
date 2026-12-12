# Aluguer de Carros — ASP.NET Core MVC

Aplicação web de gestão de alugueres de carros, desenvolvida em ASP.NET Core MVC com Entity Framework Core e SQLite, no âmbito da UFCD 10792 – Programação ASP.Net Core MVC (Tecnisign).

## Funcionalidades

- Listagem de alugueres numa tabela
- Registo de novos alugueres com validação (Data Annotations)
- Edição e exclusão de registos com página de confirmação
- Página inicial personalizada
- Tema Bootswatch (Sandstone) e ícones Bootstrap Icons

## Tecnologias

| Tecnologia | Versão |
| --- | --- |
| .NET / ASP.NET Core MVC | 10 |
| Entity Framework Core (SQLite) | 9.0.0 |
| Bootstrap / Bootswatch Sandstone | 5.3 |
| Bootstrap Icons | 1.11.3 |

## Como executar

```bash
dotnet tool install --global dotnet-ef
dotnet restore
dotnet ef database update
dotnet watch
```

A aplicação abre em http://localhost:5090.

## Estrutura

| Pasta | Conteúdo |
| --- | --- |
| Controllers | HomeController e AlugueresController (CRUD) |
| Models | AluguerModel |
| Data | ApplicationDbContext |
| Migrations | Migração que cria a tabela Alugueres |
| Views | Views Razor de Home, Alugueres e Layout |
| wwwroot | Tema CSS e imagens |

## Autor

Osni Alves
