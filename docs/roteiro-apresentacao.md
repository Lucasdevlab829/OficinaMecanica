# Roteiro de apresentação

## Antes de começar
Deixe a API e o front rodando, e um terceiro terminal na pasta `backend`.

## Demonstração
| Passo | O que mostrar | Requisito |
|---|---|---|
| 1 | `dotnet test` no terminal | R2 |
| 2 | `nuget.config`, os dois `.nupkg` e o `PackageReference` | R1, R3 |
| 3 | `Program.cs`: DI, banco, JWT e CORS | R4, R7, R9 |
| 4 | Pasta `Migrations` com as duas migrations | R5 |
| 5 | Chamada sem token no arquivo `OficinaApi.http` (401) | R7 |
| 6 | Login no front e token na aba Rede do navegador | R9 |
| 7 | Cadastrar cliente com CPF inválido (erro 400 na tela) | R6, R9 |
| 8 | Cadastrar, editar e excluir um cliente (201 e 204 na aba Rede) | R6, R8 |
| 9 | Tentar excluir um cliente com veículo (regra de negócio) | R4 |
| 10 | Abrir os veículos, criar uma ordem e concluir | R8 |
| 11 | Faturamento antes e depois da conclusão | Relatório |
| 12 | Parar a API, subir de novo e mostrar que os dados continuam | Sistema |

## Perguntas prováveis
**Por que a biblioteca não depende da API nem do EF Core?**
Para as regras poderem ser testadas e reutilizadas isoladamente.

**Qual a diferença entre validação e regra de negócio no projeto?**
A validação olha apenas o dado (formato do CPF) e fica na biblioteca. A regra de negócio depende do banco ou do estado (CPF único) e fica no Service.

**Por que a versão passou de 1.0.0 para 1.1.0?**
Foi adicionada uma funcionalidade sem quebrar o que existia (MINOR). Uma correção seria 1.1.1 e uma quebra de compatibilidade seria 2.0.0.

**O que há no token JWT?**
Nome do usuário, emissor, público e expiração, assinados com HMAC SHA-256. O conteúdo é legível; a assinatura impede alterações.

**A guarda de rota garante a segurança?**
Não. Ela só controla a navegação. A proteção real é o `[Authorize]` na API.

**Para que serve o CORS?**
Para o navegador permitir que a página da porta 4200 leia respostas da API na porta 5080.
