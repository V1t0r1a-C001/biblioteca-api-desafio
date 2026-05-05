# Biblioteca API - Desafio Técnico

Projeto desenvolvido em C# (.NET) para simular o controle de uma biblioteca, incluindo cadastro de usuários, livros e empréstimos.

---

## 🚀 Tecnologias utilizadas

- C#
- ASP.NET Core
- Dapper
- SQLite
- Swagger

---

## ▶️ Como executar o projeto

Clone o repositório:

```bash
git clone https://github.com/V1t0r1a-C001/biblioteca-api-desafio.git
```

Acesse a pasta:

```bash
cd biblioteca-api-desafio
```

Execute:

```bash
dotnet restore
dotnet build
dotnet run
```

Acesse o Swagger em:

```
http://localhost:5023/swagger
```

---

## Funcionalidades implementadas

- [x] Validação de CPF duplicado no cadastro de usuário  
- [x] Validação de ISBN com exatamente 13 dígitos numéricos  
- [x] Correção de geração de multa (apenas após o prazo)  
- [x] Bloqueio de empréstimo de livro já emprestado  
- [x] Endpoint para listagem de livros  
- [x] Bloqueio de empréstimo para usuário com atraso  
- [x] Ajuste da regra de multa com limite máximo  

---

## Regras de negócio

- Usuários não podem ser cadastrados com CPF duplicado  
- Livros só podem ser cadastrados com ISBN válido (13 dígitos)  
- Um livro não pode ser emprestado se já estiver emprestado  
- Usuários com empréstimos em atraso não podem pegar novos livros  
- Multas só são aplicadas após a data prevista de devolução  