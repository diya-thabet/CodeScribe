using System;
using System.Collections.Generic;
using System.Linq;

namespace DummyBankingCore
{
    /// <summary>
    /// Represents a banking customer who can own multiple <see cref="BankAccount"/> instances
    /// and have an associated risk profile for credit assessments.
    /// </summary>
    public class Customer
    {
        private readonly List<BankAccount> _accounts = new();

        /// <summary>
        /// The unique customer identifier assigned by the bank.
        /// </summary>
        public string CustomerId { get; }

        /// <summary>
        /// The full legal name of the customer.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// The customer's email address used for notifications.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// The customer's assigned risk level for loan and credit evaluations.
        /// </summary>
        public RiskLevel Risk { get; set; }

        /// <summary>
        /// Gets the read-only collection of accounts owned by this customer.
        /// </summary>
        public IReadOnlyList<BankAccount> Accounts => _accounts.AsReadOnly();

        /// <summary>
        /// Initializes a new instance of the <see cref="Customer"/> class.
        /// </summary>
        /// <param name="fullName">The customer's full legal name.</param>
        /// <param name="email">The customer's email address.</param>
        /// <param name="risk">The initial risk assessment level.</param>
        public Customer(string fullName, string email, RiskLevel risk = RiskLevel.Standard)
        {
            CustomerId = Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();
            FullName = fullName;
            Email = email;
            Risk = risk;
        }

        /// <summary>
        /// Opens a new bank account for this customer with the specified initial deposit.
        /// </summary>
        /// <param name="initialDeposit">The starting balance for the new account.</param>
        /// <returns>The newly created <see cref="BankAccount"/>.</returns>
        public BankAccount OpenAccount(decimal initialDeposit)
        {
            if (initialDeposit < 0)
                throw new ArgumentOutOfRangeException(nameof(initialDeposit), "Initial deposit cannot be negative.");

            var account = new BankAccount(FullName, initialDeposit);
            _accounts.Add(account);
            return account;
        }

        /// <summary>
        /// Closes an existing bank account if the balance is zero.
        /// </summary>
        /// <param name="accountNumber">The account number to close.</param>
        /// <returns>True if the account was successfully closed; false if balance remaining or not found.</returns>
        public bool CloseAccount(string accountNumber)
        {
            var account = _accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
            if (account == null || account.Balance != 0)
                return false;

            _accounts.Remove(account);
            return true;
        }

        /// <summary>
        /// Calculates the total combined balance across all of this customer's accounts.
        /// </summary>
        /// <returns>The aggregate balance.</returns>
        public decimal GetTotalBalance()
        {
            return _accounts.Sum(a => a.Balance);
        }
    }
}
