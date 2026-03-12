# AutoDocGen Providers

This folder contains concrete implementations of the `IAiProvider` interface for interacting with different LLM backends.

## Overview
- `OllamaProvider`: Connects to a local Ollama instance without requiring authentication keys. Keeps all data local to the machine, answering the core project requirement for security.
- `OpenAiProvider`: Standard implementation for connecting to OpenAI's completion API (or compatible APIs like Azure OpenAI) using a Bearer token.
