# Class: TransactionLedger`1
**Full Name:** `DummyBankingCore.TransactionLedger`1`

## Overview (AI Generated)
# TransactionLedger<T>

## Overview
The `TransactionLedger<T>` class serves as a ledger for recording and managing transaction entries of a specified type `T`. It provides functionality for recording transactions, querying them by type or date range, calculating net movement, and retrieving all entries.

## Responsibilities

- **Transaction Recording**: Records new transactions of type `T` and returns a boolean indicating success.
- **Querying Transactions**:
  - Retrieves transactions filtered by type (`GetByType`).
  - Retrieves transactions within a specified date range (`GetByDateRange`).
  - Fetches all recorded transactions (`GetAll`).
- **Financial Calculations**: Computes the net monetary movement across all recorded transactions (`CalculateNetMovement`).
- **Metadata Access**: Exposes the total count of recorded transactions via the `Count` property.

## Generic Type Parameter
- `T`: The type of transaction to be stored and managed by this ledger. Must be a valid transaction type that supports the operations defined by the class.

## Properties
- `Int32 Count` { get; }

## Methods
### `Record`
**Returns:** `Boolean`
**Parameters:**
- `T transaction`

### `GetByType`
**Returns:** `IEnumerable`1`
**Parameters:**
- `TransactionType type`

### `GetByDateRange`
**Returns:** `IEnumerable`1`
**Parameters:**
- `DateTime from`
- `DateTime to`

### `CalculateNetMovement`
**Returns:** `Decimal`
**Parameters:** None

### `GetAll`
**Returns:** `IReadOnlyList`1`
**Parameters:** None

