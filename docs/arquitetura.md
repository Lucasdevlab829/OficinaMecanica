# Arquitetura

## Camadas
```mermaid
flowchart TD
    A[Front-end Angular] -->|HTTP + JWT| B[Controllers]
    B --> C[Services]
    C --> D[Biblioteca Oficina.Validacao - NuGet]
    C --> E[OficinaDbContext - EF Core]
    E --> F[(SQLite)]
    T[Testes xUnit] --> D
```

## Entidades
```mermaid
erDiagram
    CLIENTE ||--o{ VEICULO : possui
    VEICULO ||--o{ ORDEM_SERVICO : recebe
    CLIENTE {
        int Id
        string Nome
        string Cpf
        string Telefone
        string Email
    }
    VEICULO {
        int Id
        string Placa
        string Marca
        string Modelo
        int Ano
        int ClienteId
    }
    ORDEM_SERVICO {
        int Id
        string Descricao
        decimal ValorMaoDeObra
        decimal ValorPecas
        string Status
        datetime DataAbertura
        datetime DataConclusao
        int VeiculoId
    }
    USUARIO {
        int Id
        string Login
        string SenhaHash
    }
```
No banco, o status é gravado como número inteiro; na API, ele trafega como texto.

## Decisões técnicas
| Decisão | Motivo | Custo / limitação |
|---|---|---|
| Camada de Services | Mantém os Controllers sem regra de negócio | Mais arquivos |
| Injeção de dependência com interfaces | Reduz o acoplamento e permite trocar implementações | Indireção a mais |
| DTOs | Não expõe as entidades (ex.: hash de senha) | Exige mapeamento |
| Middleware de erros | Padroniza as respostas 400 e 404 | Usa exceções para controlar o fluxo |
| DbContext direto, sem Repository | O DbContext já funciona como Repository e Unit of Work | Services dependem do EF Core |
| SQLite | Não exige servidor | Não indicado para muitos acessos simultâneos; soma de decimal feita em memória |
| Angular standalone | Componentes sem NgModule, com tipagem forte | Curva de aprendizado maior |
| Token no localStorage | Mantém o login ao recarregar a página | Vulnerável em caso de XSS |
| Chave JWT no appsettings.json | Facilita rodar o trabalho | Em produção, usar segredo fora do repositório |

## Padrões de projeto no código
| Padrão | Onde aparece | Para que serve |
|---|---|---|
| Injeção de Dependência | `Program.cs`, construtores dos Controllers e Services | Quem usa não cria a própria dependência |
| Camada de Serviço (Service Layer) | `Services/` | Concentra as regras de negócio |
| DTO | `Modelos/Dtos.cs` | Define o que entra e sai da API |
| Repository e Unit of Work | `DbContext` e `DbSet` do EF Core | Acesso a dados e gravação em uma transação |
| Chain of Responsibility | Pipeline de middlewares, como `TratamentoErros` | Cada etapa trata a requisição e passa adiante |
| Interceptor | `token.interceptor.ts` | Anexa o token em todas as chamadas |
| Observer | `Observable` e `signal` no Angular | A tela reage quando os dados mudam |
| Singleton | Serviços Angular com `providedIn: 'root'` | Uma instância compartilhada |

## Escolha dos frameworks
| Camada | Escolhido | Alternativa | Comparação |
|---|---|---|---|
| Front-end | Angular | React | Angular já inclui rotas, formulários e HTTP; React é mais enxuto e flexível, mas exige escolher bibliotecas |
| API | ASP.NET Core | Node.js com Express | ASP.NET Core traz tipagem, DI e autenticação integradas; Express é mais simples para começar |
| Persistência | EF Core | Dapper | EF Core oferece migrations e LINQ; Dapper dá mais controle do SQL, com mais código manual |

Os dois frameworks principais também eram requisitos do enunciado.

## Metodologia de trabalho
[Descrevam como o grupo se organizou: divisão de tarefas, quadro utilizado, reuniões e entregas.]
