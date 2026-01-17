# Manipulação de Coleções e LINQ em .NET: Performance vs. Legibilidade

Bem-vindo! Este projeto destina-se a desenvolvedores iniciantes em .NET que querem comparar abordagens de manipulação de coleções usando loops tradicionais (`for`, `foreach`) e LINQ (Language Integrated Query), explorando trade-offs entre desempenho e legibilidade.

## Demonstrações Principais

- **Filtragem**: selecionar elementos com base em critérios (ex.: preço mínimo).
- **Ordenação**: ordenar elementos por uma chave (ex.: preço).
- **Transformação (Projeção)**: projetar os elementos em uma nova forma (ex.: projetar `Id` e `Name`).

## Estrutura do Projeto

```
.
├── src/
│   └── CollectionManipulation.Core/                # Lógica principal: Models, Services, Interfaces
│       ├── CollectionManipulation.Core.csproj
│       ├── Models/
│       │   └── Product.cs                           # Define o record `Product`
│       └── Services/
│           ├── ICollectionProcessorService.cs       # Interface para processamento de coleções
│           └── CollectionProcessorService.cs        # Implementação com exemplos (for/foreach/LINQ)
├── tests/
│   └── CollectionManipulation.Core.Tests/          # Testes xUnit cobrindo exemplos
│       ├── CollectionManipulation.Core.Tests.csproj
│       └── Services/
│           └── CollectionProcessorServiceTests.cs
└── docs/                                           # Documentação suplementar
```

## Instruções de Execução

1. Clone o repositório:

```bash
git clone <repository_url>
cd dotnet-linq-and-collections
```

2. Restaurar dependências:

```bash
dotnet restore
```

3. Executar testes (exibe os exemplos via testes):

```bash
dotnet test
```

4. Executar demo console (exibe exemplos interativos):

```bash
dotnet run --project src/CollectionManipulation.Console
```

## Conceitos Essenciais

- `IReadOnlyList<T>`: para expor coleções sem permitir modificações externas.
- LINQ (`Where`, `Select`, `OrderBy`, `FirstOrDefault`): escrita declarativa e concisa.
- Loops (`for`, `foreach`): controle explícito sobre iteração, às vezes com menos alocação intermediária.

## Considerações de Performance

LINQ tende a melhorar legibilidade e reduzir código boilerplate. Em cenários sensíveis a desempenho (hot paths) pode ser relevante medir e preferir implementações que evitem alocações desnecessárias. Sempre meça antes de otimizar.

## Testes

Os testes em `tests/CollectionManipulation.Core.Tests` verificam que as versões com `for`/`foreach` e as versões com LINQ produzem resultados equivalentes para filtragem, projeção, busca e ordenação.

## Exemplos de Uso

O projeto `src/CollectionManipulation.Console` contém um demo que instancia alguns `Product`s e demonstra:

- Filtragem por preço (>= 10)
- Projeção (`Id`, `Name`)
- Busca por produto (`Desk`)
- Ordenação por preço

## Benchmarks

Existe um projeto de benchmarks dedicado em `src/CollectionManipulation.Benchmarks` que usa [BenchmarkDotNet]. Ele compara as implementações de exemplo (for, foreach, LINQ) para as operações principais: filtragem, projeção, busca e ordenação.

- O que mede: tempo (latência) e uso de memória (GC/allocations) por operação.
- Cenários: são executados com diferentes tamanhos (`N`) configurados em `CollectionBenchmarks` (ex.: 1000, 10000).

Como executar

1. Executar toda a suíte de benchmarks (leva alguns minutos; rode em máquina silenciosa):

```bash
dotnet run --project src/CollectionManipulation.Benchmarks -c Release
```

2. Executar um benchmark específico (recomendado editar `Program.cs` para usar `BenchmarkSwitcher` e aceitar filtros via args). Exemplo de `Program.cs` alternativo:

```csharp
using BenchmarkDotNet.Running;

public class Program
{
	public static void Main(string[] args)
	{
		BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
	}
}
```

Com esse `Program.cs` você pode filtrar por nome (ex.: `--filter Filter_Linq`) ou rodar um benchmark específico fornecendo `--filter` ou `--list` conforme a documentação do BenchmarkDotNet.

Onde encontrar resultados

- O BenchmarkDotNet gera artefatos em `bin/Release/net8.0/BenchmarkDotNet.Artifacts/<run-id>/` com arquivos HTML, CSV e logs.
- Os relatórios HTML são os melhores para leitura (abra no navegador).

Notas e recomendações

- Rode em `Release` e sem depurador conectado para resultados mais realistas.
- Benchmarks podem tentar definir prioridade alta do processo; se o sistema bloquear essa ação, verá mensagens de permissão (isto não invalida as medições principais).
- Para comparações mais profundas, aumente os valores de `N` em `CollectionBenchmarks` e execute em uma máquina dedicada.

[BenchmarkDotNet]: https://benchmarkdotnet.org/
