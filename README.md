# ATM-simulator

**Simulador de caixa eletrônico desenvolvido em C#/.NET 10, com PostgreSQL e Entity Framework Core.**

O sistema permite consultar saldo, depositar, sacar e consultar o extrato de uma conta bancária.

![C#](https://img.shields.io/badge/C%23-.NET%2010-512BD4?logo=dotnet)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Database-4169E1?logo=postgresql)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework-Core-512BD4)
![Status](https://img.shields.io/badge/Status-Concluído-success)

---

## Pré-requisitos

Antes de executar o projeto, instale:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/)
- Ferramenta `dotnet-ef` 10

## Executar o projeto

1. Configure usuário, senha e demais parâmetros PostgreSQL em `Data/ATM_simulatorContext.cs`.
2. Crie o banco de dados `ATM`.
3. Na raiz do projeto, execute os comandos:

```bash
dotnet restore
dotnet ef database update
dotnet run
```

### Inicialização do sistema

Ao iniciar, o programa solicita o número da conta de um usuário já cadastrado no banco de dados. Certifique-se de que existam contas cadastradas antes de utilizar o sistema.

#### Exemplo de SQL para cadastrar dois usuários

```sql
INSERT INTO "Accounts" ("Name", "NumberAccount", "Balance")
VALUES
    ('Carlos Mendes', 100001, 1500.00),
    ('Julia Ferreira', 100007, 2800.00);
```

Após executar o SQL, informe `100001` ou `100007` ao iniciar o programa para acessar uma das contas.

---

## Arquitetura e funcionamento

O `Program` instancia o contexto, os repositórios, o serviço e o menu.

O menu chama o serviço; o serviço busca a conta, aplica as regras do domínio e usa os repositórios para persistir ou consultar dados.

Depósitos e saques registram uma transação e salvam as alterações.

Conta inexistente, valor inválido e saldo insuficiente geram exceções próprias, não capturadas pelo menu.

### Classes e contratos

```mermaid
classDiagram
    class Program {
        <<entry point>>
    }
    class ATMMenu {
        -AccountService _accountService
        -int _numberAccount
        +DisplayMenu()
        +ReadOption() string
        +IsValidOption(option) bool
        +RunMenu() Task
        +ReadAccountNumber() int
        +ShowBalance() Task
        +ReadAmount() decimal
        +MakeDeposit() Task
        +MakeWithdraw() Task
        +ShowStatement() Task
    }
    class AccountService {
        -IAccountRepository _accountRepository
        -ITransactionRepository _transactionRepository
        +GetBalance(numberAccount) Task~decimal~
        +Deposit(numberAccount, value) Task
        +Withdraw(numberAccount, value) Task
        +GetStatement(numberAccount) Task~List~
    }
    class IAccountRepository {
        <<interface>>
        +GetAccount(numberAccount) Task~Account?~
        +SaveChangesAsync() Task
    }
    class ITransactionRepository {
        <<interface>>
        +AddTransaction(transaction) Task
        +GetStatement(accountId) Task~List~
    }
    class AccountRepository {
        -ATM_simulatorContext _context
        +GetAccount(numberAccount) Task~Account?~
        +SaveChangesAsync() Task
    }
    class TransactionRepository {
        -ATM_simulatorContext _context
        +AddTransaction(transaction) Task
        +GetStatement(accountId) Task~List~
    }
    class ATM_simulatorContext {
        +DbSet~Account~ Accounts
        +DbSet~AccountTransaction~ Transactions
        +OnConfiguring(optionsBuilder)
        +OnModelCreating(modelBuilder)
    }
    class Account {
        +int Id
        +string Name
        +int NumberAccount
        +decimal Balance
        +IReadOnlyCollection~AccountTransaction~ Transaction
        +Deposit(value)
        +Withdraw(value)
    }
    class AccountTransaction {
        +int Id
        +decimal Value
        +TransactionType Type
        +DateTime DateTime
        +int AccountId
        +Account Account
    }
    class TransactionType {
        <<enumeration>>
        Deposit
        Withdraw
    }
    class AccountNotFoundException {
        +AccountNotFoundException(message)
    }
    class InsufficientBalanceException {
        +InsufficientBalanceException(message)
    }
    class InvalidTransactionAmountException {
        +InvalidTransactionAmountException(message)
    }
    class Exception

    Program ..> ATM_simulatorContext : configura
    Program ..> AccountRepository : instancia
    Program ..> TransactionRepository : instancia
    Program ..> AccountService : instancia
    Program ..> ATMMenu : inicia
    ATMMenu --> AccountService : usa
    AccountService --> IAccountRepository : consulta e salva
    AccountService --> ITransactionRepository : registra e lista
    IAccountRepository <|.. AccountRepository
    ITransactionRepository <|.. TransactionRepository
    AccountRepository --> ATM_simulatorContext
    TransactionRepository --> ATM_simulatorContext
    ATM_simulatorContext --> Account
    ATM_simulatorContext --> AccountTransaction
    Account "1" *-- "0..*" AccountTransaction : Transaction
    AccountTransaction --> TransactionType
    AccountService ..> AccountNotFoundException : lança
    Account ..> InsufficientBalanceException : lança
    Account ..> InvalidTransactionAmountException : lança
    Exception <|-- AccountNotFoundException
    Exception <|-- InsufficientBalanceException
    Exception <|-- InvalidTransactionAmountException
```

### Fluxo de operações

```mermaid
flowchart TD
    start([Início]) --> account[Solicitar número da conta]
    account --> menu{Opção do menu}
    menu -->|1| balance[Buscar conta e exibir saldo]
    menu -->|2| deposit[Solicitar valor do depósito]
    menu -->|3| withdraw[Solicitar valor do saque]
    menu -->|4| statement[Buscar e exibir transações da conta]
    menu -->|0| finish([Encerrar])
    menu -->|Outra| invalid[Informar opção inválida]
    invalid --> menu
    deposit --> find[Buscar conta pelo número]
    withdraw --> find
    balance --> find
    statement --> find
    find -->|Não encontrada| missing[AccountNotFoundException]
    find -->|Encontrada| operation{Operação}
    operation -->|Saldo| show[Exibir Balance]
    operation -->|Extrato| list[Consultar Transactions por AccountId]
    operation -->|Depósito ou saque| validate{Valor maior que zero?}
    validate -->|Não| invalidAmount[InvalidTransactionAmountException]
    validate -->|Sim| kind{Saque?}
    kind -->|Não: depósito| update[Atualizar saldo e criar transação]
    kind -->|Sim| enough{Saldo suficiente?}
    enough -->|Não| insufficient[InsufficientBalanceException]
    enough -->|Sim| update
    update --> save[Salvar alterações no PostgreSQL]
    show --> menu
    list --> menu
    save --> menu
    missing --> error[Exceção não capturada]
    invalidAmount --> error
    insufficient --> error
    error --> stop([Operação interrompida])
```

---

## Banco de dados

O contexto usa PostgreSQL (banco `ATM`).

- `Type` é armazenado como inteiro:
  - `Deposit = 0`
  - `Withdraw = 1`
- A FK `AccountId` é obrigatória e indexada.
- A relação está configurada com exclusão em cascata.

### Modelo entidade-relacionamento

```mermaid
erDiagram
    Accounts ||--o{ Transactions : possui
    Accounts {
        int Id PK
        string Name "nullable"
        int NumberAccount
        decimal Balance
    }
    Transactions {
        int Id PK
        decimal Value
        int Type "0 Deposit, 1 Withdraw"
        datetime DateTime
        int AccountId FK
    }
```

### Migrações

As migrações `RenomeiaTabela` e `UpdateAccountModel` criam as tabelas `Accounts` e `Transactions` e renomeiam `Accounts.Holder` para `Accounts.Name`.

`ATM_simulatorContextModelSnapshot` registra o modelo atual.
