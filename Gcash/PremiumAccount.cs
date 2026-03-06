using System;

namespace CLMobileBanking
{
    public class PremiumAccount : BankAccount
    {
        private const decimal DailyLimit = 50000;

        public PremiumAccount(string accountNumber, string accountName, decimal initialDeposit, string pin)
            : base(accountNumber, accountName, initialDeposit, pin) { }

        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Invalid withdrawal amount.");
                return false;
            }

            if (DateTime.Now.Date > LastWithdrawalDate.Date)
            {
                DailyWithdrawnAmount = 0;
                LastWithdrawalDate = DateTime.Now.Date;
            }

            if (amount > GetBalance())
            {
                Console.WriteLine("Error: Insufficient balance.");
                return false;
            }

            if (DailyWithdrawnAmount + amount > DailyLimit)
            {
                Console.WriteLine($"Error: This exceeds your daily withdrawal limit of ₱{DailyLimit:F2}. Remaining limit: ₱{DailyLimit - DailyWithdrawnAmount:F2}");
                return false;
            }

            DeductBalance(amount);
            DailyWithdrawnAmount += amount;
            RecordTransaction(TransactionType.Withdrawal, amount);
            Console.WriteLine($"Successfully withdrawn ₱{amount:F2}.");
            return true;
        }
    }
}