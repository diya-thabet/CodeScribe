namespace DummyBankingCore
{
    /// <summary>
    /// Enumerates the different types of banking transactions supported by the system.
    /// </summary>
    public enum TransactionType
    {
        /// <summary>Adding funds to an account.</summary>
        Deposit,

        /// <summary>Removing funds from an account.</summary>
        Withdrawal,

        /// <summary>Moving funds between two accounts.</summary>
        Transfer,

        /// <summary>A fee applied by the bank.</summary>
        Fee,

        /// <summary>Interest credited to an account.</summary>
        Interest
    }
}
