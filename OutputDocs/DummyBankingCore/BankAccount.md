# Class: BankAccount
**Full Name:** `DummyBankingCore.BankAccount`

## Overview (AI Generated)
# BankAccount

## Overview
The `BankAccount` class represents a bank account with basic financial operations and account information management.

## Responsibilities
- **Account Management**: Stores and manages account details including account number, owner name, and balance.
- **Financial Transactions**: Supports deposit operations and withdrawal attempts with validation.
- **Data Encapsulation**: Provides controlled access to account properties through read-only and read-write accessors.

## Properties
- **AccountNumber** (`String`) - Read-only: Unique identifier for the bank account.
- **OwnerName** (`String`) - Read-write: Name of the account owner.
- **Balance** (`Decimal`) - Read-only: Current account balance.

## Methods
- **Deposit(amount)** - Adds funds to the account.
- **TryWithdraw(amount)** - Attempts to withdraw funds from the account, returning success status.

## Properties
- `String AccountNumber` { get; }
- `String OwnerName` { get; set; }
- `Decimal Balance` { get; }

## Methods
### `Deposit`
**Returns:** `Void`
**Parameters:**
- `Decimal amount`

### `TryWithdraw`
**Returns:** `Boolean`
**Parameters:**
- `Decimal amount`

