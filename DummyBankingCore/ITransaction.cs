using System;

namespace DummyBankingCore
{
    /// <summary>
    /// Defines the contract for a financial transaction within the banking system.
    /// </summary>
    public interface ITransaction
    {
        /// <summary>
        /// Gets the unique identifier for this transaction.
        /// </summary>
        Guid TransactionId { get; }

        /// <summary>
        /// Gets the monetary amount involved in the transaction.
        /// </summary>
        decimal Amount { get; }

        /// <summary>
        /// Gets the timestamp when the transaction was created.
        /// </summary>
        DateTime Timestamp { get; }

        /// <summary>
        /// Gets the type of transaction (Deposit, Withdrawal, Transfer).
        /// </summary>
        TransactionType Type { get; }

        /// <summary>
        /// Executes the transaction against the target account.
        /// </summary>
        /// <returns>True if the transaction was successfully applied; otherwise false.</returns>
        bool Execute();

        /// <summary>
        /// Reverses a previously executed transaction.
        /// </summary>
        void Rollback();
    }
}
