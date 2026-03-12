using System;

namespace DummyBankingCore
{
    /// <summary>
    /// Represents a basic customer bank account with deposit, withdrawal, and balance tracking logic.
    /// </summary>
    public class BankAccount
    {
        private decimal _balance;

        /// <summary>
        /// The unique identifier of the bank account.
        /// </summary>
        public string AccountNumber { get; }

        /// <summary>
        /// The full legal name of the account holder.
        /// </summary>
        public string OwnerName { get; set; }

        /// <summary>
        /// The current usable funds in the account.
        /// </summary>
        public decimal Balance => _balance;

        /// <summary>
        /// Initializes a new instance of a bank account.
        /// </summary>
        /// <param name="ownerName">The name of the account owner.</param>
        /// <param name="initialBalance">The starting balance of the account.</param>
        public BankAccount(string ownerName, decimal initialBalance)
        {
            OwnerName = ownerName;
            _balance = initialBalance;
            AccountNumber = Guid.NewGuid().ToString().Substring(0, 8);
        }

        /// <summary>
        /// Adds funds to the account.
        /// </summary>
        /// <param name="amount">The positive amount of money to deposit.</param>
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be positive.");

            _balance += amount;
        }

        /// <summary>
        /// Removes funds from the account.
        /// </summary>
        /// <param name="amount">The positive amount of money to withdraw.</param>
        /// <returns>True if the transaction was successful; otherwise false if insufficient funds exist.</returns>
        public bool TryWithdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal amount must be positive.");

            if (_balance < amount)
                return false;

            _balance -= amount;
            return true;
        }
    }
}
