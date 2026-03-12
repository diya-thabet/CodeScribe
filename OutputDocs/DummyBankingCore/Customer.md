# Class: Customer
**Full Name:** `DummyBankingCore.Customer`

## Overview (AI Generated)
# Customer

Represents a customer within the banking system, managing customer details and associated bank accounts.

## Properties

- **CustomerId**: Gets the unique identifier for the customer.
- **FullName**: Gets or sets the full name of the customer.
- **Email**: Gets or sets the email address of the customer.
- **Risk**: Gets or sets the risk level associated with the customer.
- **Accounts**: Gets the collection of bank accounts associated with the customer.

## Methods

- **OpenAccount(initialDeposit)**: Opens a new bank account for the customer with an initial deposit amount. Returns the newly created `BankAccount`.
- **CloseAccount(accountNumber)**: Closes a specified bank account by account number. Returns `true` if successful; otherwise, `false`.
- **GetTotalBalance()**: Calculates and returns the total balance across all of the customer's accounts.

## Properties
- `String CustomerId` { get; }
- `String FullName` { get; set; }
- `String Email` { get; set; }
- `RiskLevel Risk` { get; set; }
- `IReadOnlyList`1 Accounts` { get; }

## Methods
### `OpenAccount`
**Returns:** `BankAccount`
**Parameters:**
- `Decimal initialDeposit`

### `CloseAccount`
**Returns:** `Boolean`
**Parameters:**
- `String accountNumber`

### `GetTotalBalance`
**Returns:** `Decimal`
**Parameters:** None

