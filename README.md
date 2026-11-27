# Oficina Mecânica

## Integrantes
- Lucas Medeiros do Nascimento Costa - 2522719
- João Vítor Neves Lopes - 2525426

## Telas
| Tela | O que faz |
|---|---|
| Login | Autentica e guarda o token |
| Painel | Indicadores, ordens por status e últimas ordens |
| Clientes | Lista, busca, cadastro, edição e exclusão |
| Veículos do cliente | Relacionamento Cliente → Veículos → Ordens, com cadastro, edição, conclusão e exclusão |
| Faturamento | Relatório por período, com totais, ticket médio e participação por cliente |

## Cenário e regras de negócio
Sistema para uma oficina cadastrar clientes, seus veículos e ordens de serviço.

**Validações (biblioteca)**
1. Nome do cliente com 3 a 100 caracteres.
2. CPF com dígitos verificadores corretos.
3. Telefone com DDD (10 ou 11 dígitos).
4. E-mail em formato válido.
5. Placa no padrão antigo ou Mercosul.
6. Marca e modelo obrigatórios (até 50 caracteres).
7. Ano entre 1950 e o ano seguinte ao atual.
8. Descrição da ordem com 5 a 500 caracteres.
9. Valores entre 0 e 1.000.000.
10. A ordem precisa ter valor de mão de obra ou de peças.

**Regras de negócio (Services)**
- CPF e placa são únicos.
- Cliente com veículos e veículo com ordens não podem ser excluídos.
- Ordem concluída não pode ser alterada nem excluída.
- A data de conclusão é preenchida quando o status passa a ser `Concluida`.
- O relatório considera apenas ordens concluídas no período.

## Mapeamento das entidades

| Entidade | Atributos principais | Relacionamento | Validações |
|---|---|---|---|
| Cliente | Nome, Cpf, Telefone, Email | 1:N com Veiculo | 1 a 4 |
| Veiculo | Placa, Marca, Modelo, Ano | N:1 com Cliente; 1:N com OrdemServico | 5 a 7 |
| OrdemServico | Descricao, valores, Status, datas | N:1 com Veiculo | 8 a 10 |
| Usuario | Login, SenhaHash | nenhum | usado no login |

## Onde está cada requisito

| Req. | Projeto | Arquivo | Classe / método |
|---|---|---|---|
| R1 | Oficina.Validacao | ValidadorCliente.cs, ValidadorVeiculo.cs, Versao110/ValidadorOrdemServico.cs | `Validar` |
| R2 | Oficina.Validacao.Testes | Validador*Testes.cs | `CpfValido_DeveRetornarEsperado` (Theory) |
| R3 | backend | nuget.config, FeedNuGetLocal/, OficinaApi.csproj | `PackageReference` |
| R4 | OficinaApi | Program.cs, Controllers/, Services/ | `AddScoped` e construtores |
| R5 | OficinaApi | Dados/OficinaDbContext.cs, Migrations/ | `OnModelCreating` |
| R6 | OficinaApi | Controllers/ClientesController.cs, VeiculosController.cs, OrdensController.cs | `Criar`, `Atualizar`, `Excluir` |
| R7 | OficinaApi | Program.cs, Services/AutenticacaoService.cs | `AddJwtBearer`, `GerarToken`, `[Authorize]` |
| R8 | frontend | src/app/paginas/, servicos/oficina.service.ts | `Inicio`, `Clientes`, `ClienteForm`, `ClienteVeiculos` |
| R9 | frontend / OficinaApi | token.interceptor.ts, autenticado.guard.ts, login.ts, Program.cs | `tokenInterceptor`, `autenticadoGuard`, `AddCors` |
| Relatório | OficinaApi / frontend | Services/RelatorioService.cs, paginas/relatorio.ts | `FaturamentoAsync` |

## Versões do pacote (SemVer)
- **1.0.0**: validações de Cliente e Veículo.
- **1.1.0**: adiciona `ValidadorOrdemServico`. É uma funcionalidade nova que não quebra o código existente, por isso sobe o número MINOR.

## Como executar
Pré-requisitos: SDK do .NET 9 (9.0.200 ou superior) e Node.js 22.12 ou superior (ou 24).

### Primeira vez do grupo (gera os pacotes e as migrations)
```powershell
cd backend
powershell -ExecutionPolicy Bypass -File .\preparar.ps1
```
Depois, faça commit das pastas `FeedNuGetLocal` e `OficinaApi/Migrations`.

### Em qualquer máquina
```
cd backend
dotnet test

cd OficinaApi
dotnet tool restore
dotnet ef database update
dotnet run
```
Em outro terminal:
```
cd frontend
npm install
npx ng serve
```
- Front: http://localhost:4200
- API: http://localhost:5080

## Login padrão
Usuário: `admin` — Senha: `Admin@123`
