# AutoDocGen Core

This directory contains the central business logic of the application, such as extraction processes and orchestration.

## Overview
- `IAssemblyExtractor`: The interface defining how to interact with assemblies.
- `ReflectionAssemblyExtractor`: The production implementation applying `System.Reflection` to generate the `MetadataModels`.

This layer adheres to the Single Responsibility Principle by ensuring it only concerns itself with discovering symbols from .NET assemblies.
