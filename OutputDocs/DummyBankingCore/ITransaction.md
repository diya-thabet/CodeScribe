# Interface: ITransaction
**Full Name:** `DummyBankingCore.ITransaction`

## Overview (AI Generated)
# ITransaction Interface

## Overview
The `ITransaction` interface defines the contract for transaction operations within the banking system. It provides the essential functionality for executing and rolling back transactions while exposing key transaction details.

## Responsibilities

### Transaction Operations
- **Execute**: Performs the transaction operation, returning a boolean indicating success or failure
- **Rollback**: Reverts the transaction state when necessary

### Transaction Data Access
- **TransactionId**: Unique identifier for the transaction (read-only)
- **Amount**: Transaction amount value (read-only)
- **Timestamp**: Creation time of the transaction (read-only)
- **Type**: Transaction type enumeration (read-only)

## Usage
This interface serves as a standard contract for implementing various transaction types within the banking core system, ensuring consistent behavior across different transaction implementations.

## Properties
- `Guid TransactionId` { get; }
- `Decimal Amount` { get; }
- `DateTime Timestamp` { get; }
- `TransactionType Type` { get; }

## Methods
### `Execute`
**Returns:** `Boolean`
**Parameters:** None

### `Rollback`
**Returns:** `Void`
**Parameters:** None

