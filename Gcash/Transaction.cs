using System;

namespace CLMobileBanking
{
    public class Transaction
    {
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public decimal BalanceAfterTransaction { get; set; }

        public override string ToString()
        {
            return $"[{Date:yyyy-MM-dd HH:mm:ss}] {Type,-12} | Amount: ₱{Amount,10:F2} | Balance: ₱{BalanceAfterTransaction:F2}";
        }
    }
}