# AutoDocGen Models

This folder contains the core data structures used by the application, following standard Domain-Driven Design and SOLID principles separating data representation from logic.

## Overview
- `AssemblyMetadata`: The root container for an extracted DLL.
- `NamespaceMetadata`: Organizing structure for classes/interfaces.
- `TypeMetadata`: Detailed representation of an individual class/struct/enum/interface.
- `MethodMetadata` / `PropertyMetadata`: Component-level representations.

These classes are strictly used for serializing extracted reflection data into a clean JSON structure that the AI Providers can understand.
