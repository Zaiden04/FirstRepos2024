namespace PharmacyManagement.Data
{
    /// <summary>
    /// Thrown when an operation is technically possible but not allowed by a
    /// rule of the pharmacy system (for example "the last administrator
    /// cannot be deleted"). The message is written for the end user, so the
    /// forms can show it as it is.
    /// </summary>
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message)
        {
        }
    }
}
