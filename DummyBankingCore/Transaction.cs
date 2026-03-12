using System;

namespace DummyBankingCore
{
    /// <summary>
    /// Concrete implementation of <see cref="ITransaction"/> representing a single banking operation
    /// that targets a specific <see cref="BankAccount"/>.
    /// </summary>
    public class Transaction : ITransaction
    {
        private readonly BankAccount _targetAccount;
        private bool _executed;

        /// <inheritdoc />
        public Guid TransactionId { get; }

        /// <inheritdoc />
        public decimal Amount { get; }

        /// <inheritdoc />
        public DateTime Timestamp { get; }

        /// <inheritdoc />
        public TransactionType Type { get; }

        /// <summary>
        /// An optional memo or description attached to this transaction.
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Transaction"/> class.
        /// </summary>
        /// <param name="targetAccount">The account this transaction operates on.</param>
        /// <param name="amount">The monetary amount.</param>
        /// <param name="type">The type of transaction.</param>
        /// <param name="memo">An optional description.</param>
        public Transaction(BankAccount targetAccount, decimal amount, TransactionType type, string memo = "")
        {
            _targetAccount = targetAccount ?? throw new ArgumentNullException(nameof(targetAccount));
            Amount = amount;
            Type = type;
            Memo = memo;
            TransactionId = Guid.NewGuid();
            Timestamp = DateTime.UtcNow;
            _executed = false;
        }

        /// <inheritdoc />
        public bool Execute()
        {
            if (_executed)
                throw new InvalidOperationException("Transaction has already been executed.");

            switch (Type)
            {
                case TransactionType.Deposit:
                case TransactionType.Interest:
                    _targetAccount.Deposit(Amount);
                    _executed = true;
                    return true;

                case TransactionType.Withdrawal:
                case TransactionType.Fee:
                    _executed = _targetAccount.TryWithdraw(Amount);
                    return _executed;

                default:
                    throw new NotSupportedException($"Transaction type '{Type}' is not supported for single-account operations.");
            }
        }

        /// <inheritdoc />
        public void Rollback()
        {
            if (!_executed)
                throw new InvalidOperationException("Cannot rollback a transaction that has not been executed.");

            switch (Type)
            {
                case TransactionType.Deposit:
                case TransactionType.Interest:
                    _targetAccount.TryWithdraw(Amount);
                    break;

                case TransactionType.Withdrawal:
                case TransactionType.Fee:
                    _targetAccount.Deposit(Amount);
                    break;
            }

            _executed = false;
        }
    }
}
