using System;
using System.Collections.Generic;
using System.Linq;

namespace CLMobileBanking
{
    public class BankSystem
    {
        private List<BankAccount> accounts;
        private BankAccount loggedInAccount;

        public BankSystem()
        {
            accounts = new List<BankAccount>();
        }

        public void Start()
        {
            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("=== POLANGUI MOBILE BANKING  ===");
                Console.WriteLine("1. Register Account");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": CreateAccount(); break;
                    case "2": Login(); break;
                    case "3": isRunning = false; break;
                    default: ShowError("Invalid selection."); break;
                }
            }
        }

        private void CreateAccount()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTER NEW ACCOUNT ===");

            string mobileNumber = "";
            while (true)
            {
                Console.Write("Enter Mobile Number (11 digits): ");
                mobileNumber = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(mobileNumber) || mobileNumber.Length != 11 || !mobileNumber.All(char.IsDigit))
                {
                    Console.WriteLine("Error: Mobile number must be exactly 11 numeric digits. Please try again.\n");
                    continue; // Restarts the mobile number loop
                }

                if (accounts.Exists(a => a.AccountNumber == mobileNumber))
                {
                    Console.WriteLine("Error: This mobile number is already registered. Please try a different one.\n");
                    continue; // Restarts the mobile number loop
                }

                break; // Valid input! Breaks out of the loop and moves to Name.
            }

            string name = "";
            while (true)
            {
                Console.Write("Enter Full Name: ");
                name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name) || name.Any(char.IsDigit))
                {
                    Console.WriteLine("Error: Invalid name. Name cannot be empty and must not contain numbers. Please try again.\n");
                    continue;
                }

                break;
            }

            string pin = "";
            while (true)
            {
                Console.Write("Enter 4-Digit PIN: ");
                pin = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(pin) || pin.Length != 4 || !pin.All(char.IsDigit))
                {
                    Console.WriteLine("Error: PIN must be exactly 4 numeric digits. Please try again.\n");
                    continue;
                }

                break;
            }

            while (true)
            {
                Console.WriteLine("\nSelect Account Level:");
                Console.WriteLine("1. Basic Wallet (Daily Cash Out Limit: PHP 10,000)");
                Console.WriteLine("2. Fully Verified Wallet (Daily Cash Out Limit: PHP 50,000)");
                Console.Write("Choice: ");
                string typeChoice = Console.ReadLine();

                if (typeChoice == "1")
                {
                    accounts.Add(new SavingsAccount(mobileNumber, name, 0m, pin));
                    ShowSuccess($"Basic Wallet created successfully! Your balance is PHP 0.00.");
                    break;
                }
                else if (typeChoice == "2")
                {
                    accounts.Add(new PremiumAccount(mobileNumber, name, 0m, pin));
                    ShowSuccess($"Verified Wallet created successfully! Your balance is PHP 0.00.");
                    break;
                }
                else
                {
                    Console.WriteLine("Error: Invalid selection. Please type 1 or 2.\n");
                }
            }
        }

        private void Login()
        {
            Console.Clear();
            Console.WriteLine("=== SYSTEM LOGIN ===");

            Console.Write("Enter Mobile Number: ");
            string accNum = Console.ReadLine();

            BankAccount account = accounts.Find(a => a.AccountNumber == accNum);

            if (account == null)
            {
                ShowError("Account not found.");
                return;
            }

            if (account.IsLocked)
            {
                ShowError("This account is locked due to too many failed login attempts.");
                return;
            }

            while (true)
            {
                Console.Write("Enter 4-Digit PIN: ");
                string pin = Console.ReadLine();

                if (account.ValidatePIN(pin))
                {
                    loggedInAccount = account;
                    ShowSuccess($"Welcome back, {account.AccountName}!");
                    AccountMenu(); 
                    break;
                }
                else
                {
                    if (account.IsLocked)
                    {
                        ShowError("Incorrect PIN. Maximum attempts reached. Account is now LOCKED.");
                        break; 
                    }
                    else
                    {
                  
                        Console.WriteLine($"Error: Incorrect PIN. Attempts remaining: {3 - account.FailedLoginAttempts}\n");
                    }
                }
            }
        }
        

        private void AccountMenu()
        {
            bool isLoggedIn = true;
            while (isLoggedIn)
            {
                Console.Clear();
                Console.WriteLine($"=== GCASH DASHBOARD | Mobile No: {loggedInAccount.AccountNumber} ===");
                loggedInAccount.ShowBalance();
                Console.WriteLine("1. Cash In");
                Console.WriteLine("2. Cash Out");
                Console.WriteLine("3. Express Send (Transfer)");
                Console.WriteLine("4. Transaction History");
                Console.WriteLine("5. Logout");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": PerformDeposit(); break;
                    case "2": PerformWithdrawal(); break;
                    case "3": PerformTransfer(); break;
                    case "4":
                        loggedInAccount.ShowTransactionHistory();
                        Pause();
                        break;
                    case "5":
                        loggedInAccount = null;
                        isLoggedIn = false;
                        break;
                    default: ShowError("Invalid selection."); break;
                }
            }
        }

        private void PerformDeposit()
        {
            Console.Write("\nEnter amount to Cash In: PHP ");
            try
            {
                decimal amount = decimal.Parse(Console.ReadLine());
                // ERROR HANDLING: Block negative numbers and zero at the UI level
                if (amount <= 0)
                {
                    Console.WriteLine("Error: Amount must be greater than zero.");
                }
                else
                {
                    loggedInAccount.Deposit(amount);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid input. Please enter numeric values only.");
            }
            Pause();
        }

        private void PerformWithdrawal()
        {
            Console.Write("\nEnter amount to Cash Out: PHP ");
            try
            {
                decimal amount = decimal.Parse(Console.ReadLine());
                // ERROR HANDLING: Block negative numbers and zero
                if (amount <= 0)
                {
                    Console.WriteLine("Error: Amount must be greater than zero.");
                }
                else
                {
                    loggedInAccount.Withdraw(amount);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid input. Please enter numeric values only.");
            }
            Pause();
        }

        private void PerformTransfer()
        {
            Console.Write("\nEnter recipient Mobile Number: ");
            string receiverAccNum = Console.ReadLine();

            if (receiverAccNum == loggedInAccount.AccountNumber)
            {
                Console.WriteLine("Error: You cannot send money to yourself.");
                Pause();
                return;
            }

            BankAccount receiver = accounts.Find(a => a.AccountNumber == receiverAccNum);

            if (receiver == null)
            {
                Console.WriteLine("Error: Recipient mobile number not found.");
                Pause();
                return;
            }

            Console.Write("Enter amount to Send: PHP ");
            try
            {
                decimal amount = decimal.Parse(Console.ReadLine());
                // ERROR HANDLING: Block negative numbers and zero
                if (amount <= 0)
                {
                    Console.WriteLine("Error: Amount must be greater than zero.");
                }
                else
                {
                    loggedInAccount.Transfer(receiver, amount);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid input. Please enter numeric values only.");
            }
            Pause();
        }

        private void ShowSuccess(string message)
        {
            Console.WriteLine($"\n{message}");
            Pause();
        }

        private void ShowError(string message)
        {
            Console.WriteLine($"\n{message}");
            Pause();
        }

        private void Pause()
        {
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}