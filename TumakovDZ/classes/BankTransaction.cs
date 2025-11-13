namespace TumakovDZ.Classes
{
    internal class BankTransaction
    {
        public readonly DateTime TransactionDate;
        public readonly decimal Amount;
        public BankTransaction(decimal amount)
        {
            TransactionDate = DateTime.Now;
            Amount = amount;
        }
        public override string ToString()
        {
            return $"{TransactionDate} - {Amount}";
        }
    }
}
