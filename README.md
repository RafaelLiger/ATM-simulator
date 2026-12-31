# ATM-simulator

[Português](#atm-simulator) | [English](#english-version)

Este projeto é um desafio de programação orientada a objetos em C# para praticar os princípios **SOLID**, usando a simulação de um caixa eletrônico como contexto.

![C#](https://img.shields.io/badge/C%23-linguagem-239120?logo=csharp&logoColor=white) ![.NET](https://img.shields.io/badge/.NET-plataforma-512BD4?logo=dotnet&logoColor=white)

## Como executar

1. Instale o **SDK do .NET**.
2. Clone o repositório e entre na pasta do projeto.
3. Localize o arquivo `.csproj` e execute:

```bash
dotnet restore <caminho-do-arquivo.csproj>
dotnet run --project <caminho-do-arquivo.csproj>
```

Substitua `<caminho-do-arquivo.csproj>` pelo caminho do arquivo encontrado. O comando `dotnet run` compila e inicia o programa.

## Diagramas

Os diagramas abaixo mostram um modelo conceitual do domínio e um fluxo de uso esperado para a simulação.

### Classes

```mermaid
classDiagram
		class CaixaEletronico {
			+iniciarAtendimento()
		}
		class Cliente {
			+identificar()
		}
		class Conta {
			+consultarSaldo()
			+realizarOperacao()
		}
		class Operacao {
			<<interface>>
			+executar(conta)
		}
		class Saque
		class Deposito
		class ConsultaSaldo
		Cliente --> CaixaEletronico : utiliza
		CaixaEletronico --> Conta : atende
		Conta --> Operacao : recebe
		Operacao <|.. Saque
		Operacao <|.. Deposito
		Operacao <|.. ConsultaSaldo
```

### Caso de uso

```mermaid
flowchart LR
		cliente[Cliente] --> iniciar((Iniciar atendimento))
		cliente --> identificar((Identificar-se))
		cliente --> consultar((Consultar saldo))
		cliente --> sacar((Sacar))
		cliente --> depositar((Depositar))
		iniciar -. inclui .-> identificar
```

<details>
<summary>English version</summary>

## ATM-simulator

This project is a C# object-oriented programming challenge for practicing the **SOLID** principles, using an ATM simulation as its context.

![C#](https://img.shields.io/badge/C%23-language-239120?logo=csharp&logoColor=white) ![.NET](https://img.shields.io/badge/.NET-platform-512BD4?logo=dotnet&logoColor=white)

### How to run

1. Install the **.NET SDK**.
2. Clone the repository and open the project folder.
3. Locate the `.csproj` file and run:

```bash
dotnet restore <path-to-project.csproj>
dotnet run --project <path-to-project.csproj>
```

Replace `<path-to-project.csproj>` with the path to the file you found. The `dotnet run` command builds and starts the program.

### Diagrams

The diagrams below show a conceptual domain model and an expected use flow for the simulation.

#### Classes

```mermaid
classDiagram
		class CaixaEletronico {
			+iniciarAtendimento()
		}
		class Cliente {
			+identificar()
		}
		class Conta {
			+consultarSaldo()
			+realizarOperacao()
		}
		class Operacao {
			<<interface>>
			+executar(conta)
		}
		class Saque
		class Deposito
		class ConsultaSaldo
		Cliente --> CaixaEletronico : uses
		CaixaEletronico --> Conta : serves
		Conta --> Operacao : accepts
		Operacao <|.. Saque
		Operacao <|.. Deposito
		Operacao <|.. ConsultaSaldo
```

#### Use case

```mermaid
flowchart LR
		cliente[Customer] --> iniciar((Start session))
		cliente --> identificar((Identify))
		cliente --> consultar((Check balance))
		cliente --> sacar((Withdraw))
		cliente --> depositar((Deposit))
		iniciar -. includes .-> identificar
```

</details>
