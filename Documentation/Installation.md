# Installation

## Requirements
Before installing **Belin UI**, you need to make sure you have
the [.NET SDK](https://learn.microsoft.com/en-us/dotnet/core/sdk)
and [Node.js](https://nodejs.org) up and running.
		
You can verify if you're already good to go with the following commands:

```powershell
dotnet --version
# 11.0.101

node --version
# v26.15.0
```

## Installing the .NET assembly with NuGet package manager

### 1. Install it
From a command prompt, run:

```powershell
dotnet package add Belin.UI
```

### 2. Import it
Now in your [F#](https://learn.microsoft.com/en-us/dotnet/fsharp) code, you can use:

```fsharp
open Belin.UI
```

## Installing the Node.js module with npm package manager

### 1. Install it
From a command prompt, run:

```powershell
npm install @cedx/ui
```

### 2. Import it
Now in your [JavaScript](https://developer.mozilla.org/docs/Web/JavaScript) code, you can use:

```typescript
import {...} from "@cedx/ui";
```
