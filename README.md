
# DotNet.DuplicateFinder

A lightweight and extensible .NET library for detecting
duplicate objects and records using customizable matching strategies.

## Installation

```bash
dotnet add package DotNet.DuplicateFinder
```

## Basic Usage

```csharp
using DotNet.DuplicateFinder;

var duplicates = DuplicateFinder
    .For(users)
    .MatchBy(x => x.Email)
    .Find();
```

## Case-Insensitive Matching

```csharp
var duplicates = DuplicateFinder
    .For(users)
    .MatchBy(
        x => x.Email,
        StringComparer.OrdinalIgnoreCase)
    .Find();
```

## Multiple Property Matching

```csharp
var duplicates = DuplicateFinder
    .For(users)
    .MatchBy(x => new { x.Name, x.Email })
    .Find();
```

## Features

- Generic object support
- Single-property matching
- Multiple-property matching
- Custom equality comparers
- Duplicate grouping
- .NET 10 support

## License

MIT
