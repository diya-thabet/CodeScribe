using System;
using System.Collections.Generic;
using System.Linq;

namespace DummyBankingCore
{
    /// <summary>
    /// A generic ledger that records and manages a history of transactions for auditing and reporting purposes.
    /// Implements the Repository pattern for transaction storage.
    /// </summary>
    /// <typeparam name="T">The type of transaction stored, must implement <see cref="ITransaction"/>.</typeparam>
    public class TransactionLedger<T> where T : ITransaction
    {
        private readonly List<T> _entries = new();

        /// <summary>
        /// Gets the total number of transactions recorded in this ledger.
        /// </summary>
        public int Count => _entries.Count;

        /// <summary>
        /// Adds a transaction entry to the ledger after executing it.
        /// </summary>
        /// <param name="transaction">The transaction to record.</param>
        /// <returns>True if the transaction executed and was recorded successfully.</returns>
        public bool Record(T transaction)
        {
            bool success = transaction.Execute();
            _entries.Add(transaction);
            return success;
        }

        /// <summary>
        /// Retrieves all transactions that match the specified type.
        /// </summary>
        /// <param name="type">The transaction type to filter by.</param>
        /// <returns>An enumerable of matching transactions.</returns>
        public IEnumerable<T> GetByType(TransactionType type)
        {
            return _entries.Where(e => e.Type == type);
        }

        /// <summary>
        /// Retrieves all transactions that occurred within a specific date range.
        /// </summary>
        /// <param name="from">The inclusive start date.</param>
        /// <param name="to">The inclusive end date.</param>
        /// <returns>An enumerable of transactions within the date range.</returns>
        public IEnumerable<T> GetByDateRange(DateTime from, DateTime to)
        {
            return _entries.Where(e => e.Timestamp >= from && e.Timestamp <= to);
        }

        /// <summary>
        /// Calculates the net sum of all recorded transaction amounts.
        /// Deposits and Interest are positive; Withdrawals and Fees are negative.
        /// </summary>
        /// <returns>The net monetary movement recorded in this ledger.</returns>
        public decimal CalculateNetMovement()
        {
            return _entries.Sum(e =>
            {
                return e.Type switch
                {
                    TransactionType.Deposit or TransactionType.Interest => e.Amount,
                    TransactionType.Withdrawal or TransactionType.Fee => -e.Amount,
                    _ => 0m
                };
            });
        }

        /// <summary>
        /// Returns a read-only snapshot of all recorded transactions.
        /// </summary>
        /// <returns>A read-only list of all transactions.</returns>
        public IReadOnlyList<T> GetAll()
        {
            return _entries.AsReadOnly();
        }
    }
}
