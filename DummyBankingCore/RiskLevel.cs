namespace DummyBankingCore
{
    /// <summary>
    /// Defines the credit risk categories used for customer assessment and loan eligibility.
    /// </summary>
    public enum RiskLevel
    {
        /// <summary>Minimal risk; eligible for premium services and high credit limits.</summary>
        Low,

        /// <summary>Average risk; standard banking services apply.</summary>
        Standard,

        /// <summary>Elevated risk; may require additional verification for large transactions.</summary>
        Medium,

        /// <summary>High risk; restricted from certain financial products.</summary>
        High,

        /// <summary>Critical risk; account under review or frozen.</summary>
        Critical
    }
}
