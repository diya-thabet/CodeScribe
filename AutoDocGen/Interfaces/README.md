# AutoDocGen Interfaces

This directory holds the core abstraction contracts (Interfaces) for the project, enforcing the Dependency Inversion Principle.

## Overview
- `IAiProvider`: The unifying contract for various AI backends. Ensures the orchestrators don't couple to specific HTTP or Nuget implementations of OpenAI or Ollama. 
- Further abstractions like `IAssemblyExtractor` and `IDocumentFormatter` should be placed according to their specific domains.
