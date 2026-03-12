# Class: Transaction
**Full Name:** `DummyBankingCore.Transaction`

## Overview (AI Generated)
# Transaction

**Namespace:** `DummyBankingCore`

Represents a financial transaction with immutable core properties and supports execution and rollback operations.

## Properties

| Name        | Type            | Access     | Description                              |
|-------------|-----------------|------------|------------------------------------------|
| TransactionId | Guid           | Read-only  | Unique identifier for the transaction    |
| Amount      | Decimal         | Read-only  | Transaction amount                       |
| Timestamp   | DateTime        | Read-only  | Date and time of the transaction         |
| Type        | TransactionType | Read-only  | Type of transaction                      |
| Memo        | String          | Read/Write | Optional description or note for the transaction |

## Methods

### Execute()
- **Return Type:** `Boolean`
- **Description:** Executes the transaction. Returns `true` if successful, `false` otherwise.

### Rollback()
- **Return Type:** `Void`
- **Description:** Reverses the transaction, restoring the system to its previous state.

## Properties
- `Guid TransactionId` { get; }
- `Decimal Amount` { get; }
- `DateTime Timestamp` { get; }
- `TransactionType Type` { get; }
- `String Memo` { get; set; }

## Methods
### `Execute`
**Returns:** `Boolean`
**Parameters:** None

### `Rollback`
**Returns:** `Void`
**Parameters:** None

