using System;
using System.Collections.Generic;

namespace CLMobileBanking
{
    public abstract class BankAccount
    {
        private decimal _balance;
        private string _pin;
        private List<Transaction> _transactions;

        public string AccountNumber { get; private set; } // Mobile Number
        public string AccountName { get; private set; }
        public bool IsLocked { get; private set; }
        public int FailedLoginAttempts { get; private set; }

        protected decimal DailyWithdrawnAmount;
        protected DateTime LastWithdrawalDate;

        public BankAccount(string accountNumber, string accountName, decimal initialDeposit, string pin)
        {
            AccountNumber = accountNumber;
            AccountName = accountName;
            _balance = initialDeposit;
            _pin = pin;
            _transactions = new List<Transaction>();
            IsLocked = false;
            FailedLoginAttempts = 0;
            LastWithdrawalDate = DateTime.Now.Date;

            RecordTransaction(TransactionType.Deposit, initialDeposit);
        }

        public bool ValidatePIN(string inputPin)
        {
            if (IsLocked) return false;

            if (_pin == inputPin)
            {
                FailedLoginAttempts = 0;
                return true;
            }
            else
            {
                FailedLoginAttempts++;
                if (FailedLoginAttempts >= 3)
                {
                    IsLocked = true;
                }
                return false;
            }
        }

        protected decimal GetBalance()
        {
            return _balance;
        }

        protected void DeductBalance(decimal amount)
        {
            _balance -= amount;
        }

        public abstract bool Withdraw(decimal amount);

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Cannot deposit zero or a negative value.");
                return;
            }
            if (amount > 50000)
            {
                Console.WriteLine("Error: Maximum deposit per transaction is ₱50,000.");
                return;
            }

            _balance += amount;
            RecordTransaction(TransactionType.Deposit, amount);
            Console.WriteLine($"Successfully deposited ₱{amount:F2}.");
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Current Balance: ₱{_balance:F2}");
        }

        public bool Transfer(BankAccount receiver, decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Invalid transfer amount.");
                return false;
            }
            if (_balance < amount)
            {
                Console.WriteLine("Error: Insufficient balance for transfer.");
                return false;
            }

            _balance -= amount;
            RecordTransaction(TransactionType.TransferOut, amount);

            receiver.ReceiveTransfer(amount);

            Console.WriteLine($"Successfully transferred ₱{amount:F2} to Mobile No. {receiver.AccountNumber} ({receiver.AccountName}).");
            return true;
        }

        private void ReceiveTransfer(decimal amount)
        {
            _balance += amount;
            RecordTransaction(TransactionType.TransferIn, amount);
        }

        protected void RecordTransaction(TransactionType type, decimal amount)
        {
            _transactions.Add(new Transaction
            {
                Type = type,
                Amount = amount,
                Date = DateTime.Now,
                BalanceAfterTransaction = _balance
            });
        }

        public void ShowTransactionHistory()
        {
            Console.WriteLine("\n--- Transaction History ---");
            if (_transactions.Count == 0)
            {
                Console.WriteLine("No transactions found.");
            }
            else
            {
                foreach (var t in _transactions)
                {
                    Console.WriteLine(t.ToString());
                }
            }
            Console.WriteLine("---------------------------\n");
        }
    }
}