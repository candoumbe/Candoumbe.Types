<!-- omit in toc -->
Types
----

<!-- TOC -->
  * [Types](#types)
  * [Disclaimer](#disclaimer)
  * [How it all started](#how-it-all-started)
  * [Features](#features)
    * [Calendar](#calendar)
    * [Numerics](#numerics)
    * [Strings](#strings)
      * [StringSegmentLinkedList](#stringsegmentlinkedlist)
  * [Contributing](#contributing)
<!-- TOC -->


[![GitHub Workflow Status (develop)](https://github.com/candoumbe/Candoumbe.Types/actions/workflows/integration.yml/badge.svg?branch=develop)](https://github.com/candoumbe/Candoumbe.Types/actions/workflows/integration.yml)
[![GitHub Workflow Status (nightly)](https://github.com/candoumbe/Candoumbe.Types/actions/workflows/nightly.yml/badge.svg?branch=develop)](https://github.com/candoumbe/Candoumbe.Types/actions/workflows/nightly.yml)
[![GitHub Workflow Status (main)](https://github.com/candoumbe/Candoumbe.Types/actions/workflows/delivery.yml/badge.svg?branch=main)](https://github.com/candoumbe/Candoumbe.Types/actions/workflows/delivery.yml)
[![codecov](https://codecov.io/gh/candoumbe/candoumbe.types/branch/develop/graph/badge.svg?token=FHSC41A4X3)](https://codecov.io/gh/candoumbe/candoumbe.types)
[![GitHub raw issues](https://img.shields.io/github/issues-raw/candoumbe/candoumbe.types)](https://github.com/candoumbe/candoumbe.types/issues)
[![Nuget](https://img.shields.io/nuget/vpre/candoumbe.types.core?label=Candoumbe.Types.Core)](https://nuget.org/packages/candoumbe.types.core)
[![Nuget](https://img.shields.io/nuget/vpre/candoumbe.types.calendar?label=Candoumbe.Types.Calendar)](https://nuget.org/packages/candoumbe.types.calendar)
[![Nuget](https://img.shields.io/nuget/vpre/candoumbe.types.strings?label=Candoumbe.Types.Strings)](https://nuget.org/packages/candoumbe.types.strings)
[![Nuget](https://img.shields.io/nuget/vpre/candoumbe.types.numerics?label=Candoumbe.Types.Numerics)](https://nuget.org/packages/candoumbe.types.numerics)
[![Mutation testing badge](https://img.shields.io/endpoint?label=Candoumbe.Types.Calendar&style=flat&url=https%3A%2F%2Fbadge-api.stryker-mutator.io%2Fgithub.com%2Fcandoumbe%2FCandoumbe.Types%2Fbaseline%2Fdevelop?module=Candoumbe.Types.Calendar)](https://dashboard.stryker-mutator.io/reports/github.com/candoumbe/Candoumbe.Types/baseline/develop?module=Candoumbe.Types.Calendar)
[![Mutation testing badge](https://img.shields.io/endpoint?label=Candoumbe.Types.Numerics&style=flat&url=https%3A%2F%2Fbadge-api.stryker-mutator.io%2Fgithub.com%2Fcandoumbe%2FCandoumbe.Types%2Fbaseline%2Fdevelop?module=Candoumbe.Types.Numerics)](https://dashboard.stryker-mutator.io/reports/github.com/candoumbe/Candoumbe.Types/baseline/develop?module=Candoumbe.Types.Numerics)
[![Mutation testing badge](https://img.shields.io/endpoint?label=Candoumbe.Types.Strings&style=flat&url=https%3A%2F%2Fbadge-api.stryker-mutator.io%2Fgithub.com%2Fcandoumbe%2FCandoumbe.Types%2Fbaseline%2Fdevelop?module=Candoumbe.Types.Strings)](https://dashboard.stryker-mutator.io/reports/github.com/candoumbe/Candoumbe.Types/baseline/develop?module=Candoumbe.Types.Strings)

Various custom types that can be useful when doing development.

## Quick Start with Dev Container

This project comes with a **Dev Container** configuration that provides a complete, consistent development environment across Windows, macOS, and Linux.

### 🚀 Get Started in 2 Steps

1. **Install requirements** (one-time setup):
   - [VS Code](https://code.visualstudio.com/)
   - [Docker Desktop](https://www.docker.com/products/docker-desktop)
   - Install the **Remote - Containers** extension in VS Code

2. **Open in container**:
   - Open this project in VS Code
   - A notification appears → click **"Reopen in Container"**
   - Wait for the container to build (5-10 minutes first time)
   - You're ready! The container has:
     - ✅ .NET SDK 10.0 (all target frameworks)
     - ✅ All build tools (Nuke, GitVersion, CodeCov, Stryker)
     - ✅ Pre-configured VS Code extensions
     - ✅ Git & GitHub CLI
     - ✅ Optimized caches for fast builds

**No local .NET installation needed!**

## Disclaimer

This project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

Major version zero (0.y.z) is for initial development. **Anything MAY change at any time**.

The public API SHOULD NOT be considered stable.

## How it all started

This project was born out of frustration encountered while developing a matching algorithm in a professional context.
The goal of that project was to enable the effective matching of one or more temporary workers based on :

- the assignment dates
- the declared availability of collaborators.
- their qualification ...

With the team back then, it took several weeks to get this "planning matcher" to work properly and,
at the time, I was not very happy with the result (specifically with the planning matching part of the algorithm).

That's how I started working on types from [Candoumbe.Types.Calendar](./src/Candoumbe.Types/Calendar) namespace.

## Features

All following features depend on [Candoumbe.Types.Core](https://nuget.org/packages/candoumbe.types.core) package.

### Calendar

`Calendar` namespace contains various types related to calendar operations, such as:

- `DateTimeRange`: a datetime range represents a interval between two `DateTime`s
- `DateOnlyRange`: an interval between two `DateOnly`s
- `TimeOnlyRange`: an interval between two `TimeOnly`s
- `Recurrence`: hourly, daily, weekly, monthly and yearly occurrences inside date and datetime ranges

See [the recurrence documentation](./docs/recurrence.md) for examples and diagrams.

### Numerics

`Numerics` namespace contains various types useful when you want to work with very specific numeric values such as:

- `NonNegativeInteger`: a type that can only hold non-negative integers
- `PositiveInteger`: a type that can only hold integer values greater than zero.

### Strings

`Strings` namespace contains various string-like data

#### StringSegmentLinkedList

A [StringSegmentLinkedList](./src/Candoumbe.Types.Strings/StringSegmentLinkedList.cs) is a special `IEnumerable<char>`
implementation
that can be used to perform highly performant "replace"

The multi-segment constructor accepts strings and `ReadOnlyMemory<char>`,
including mixed types:

```csharp
var list = new StringSegmentLinkedList("Hello", " ".AsMemory(), "world");
```

Empty segments are ignored. Strings and memory retain their original backing
storage. The single-segment constructor also accepts a `ReadOnlySpan<char>`,
which it copies.

```mermaid
classDiagram
    direction RL

    namespace Strings {
        class StringSegmentNode {
            + ReadonlyMemory~char~ Value
        }

        class StringSegmentLinkedList {
            - StringSegmentNode head
            - StringSegmentNode tail
            + Append(ReadOnlySpan~char~) StringSegmentLinkedList
            + Append(StringSegmentLinkedList) StringSegmentLinkedList
            + Contains(ReadOnlySpan~char~) bool
            + Contains(Func~char,bool~) bool
            + Replace(Func~char,bool~ predicate, ReadOnlySpan~char~ newValue) StringSegmentLinkedList
            + Replace(Func~char,bool~ predicate, IReadOnlyDictionaryOfChar~ReadOnlyMemory~char~~ substitutions) StringSegmentLinkedList
            + Replace(char oldValue, char newValue) StringSegmentLinkedList
            + Replace(char oldValue, ReadOnlySpan<char> newValue) StringSegmentLinkedList
            + Replace(ReadOnlySpan~char~ oldValue, ReadOnlySpan<char> newValue) StringSegmentLinkedList
        }
    }

    IEnumerableOfReadOnlyMemory~char~ <|-- StringSegmentLinkedList
    StringSegmentLinkedList "1" --> "1" StringSegmentNode: head
    StringSegmentLinkedList "0" .. "1" StringSegmentNode: tail
```

## Contributing

Contributions are welcome! Feel free to submit issues or pull requests to improve the project.
License

This project is licensed under the MIT License.
See the [LICENSE](./LICENSE) file for more details.