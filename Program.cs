using System;

class SmartATM
{
    static void Main()
    {
        // Stored account details
        string correctAccountNumber = "12345";
        string correctPin = "1111";

        int balance = 0;
        int attempts = 0;

        // Tracking
        int totalDeposits = 0;
        int totalWithdrawals = 0;
        int transactions = 0;
        int withdrawCount = 0;

        Console.WriteLine("Welcome to Smart ATM");

        // 🔐 LOGIN
        while (attempts < 3)
        {
            Console.Write("Enter Account Number: ");
            string account = Console.ReadLine();

            Console.Write("Enter PIN: ");
            string pin = Console.ReadLine();

            // Validate numeric input
            if (!int.TryParse(account, out _) || !int.TryParse(pin, out _))
            {
                Console.WriteLine("Invalid input! Numbers only.");
                continue;
            }

            if (account == correctAccountNumber && pin == correctPin)
            {
                Console.WriteLine("Login successful!");
                break;
            }
            else
            {
                attempts++;
                Console.WriteLine("Incorrect details. Try again.");
            }
        }

        if (attempts == 3)
        {
            Console.WriteLine("Too many attempts. Session locked.");
            return;
        }

        // 🏧 MENU LOOP
        while (true)
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Exit");

            Console.Write("Select option: ");
            string choice = Console.ReadLine();

            // Validate numeric input
            if (!int.TryParse(choice, out int option))
            {
                Console.WriteLine("Invalid input!");
                continue;
            }

            switch (option)
            {
                // 💰 DEPOSIT
                case 1:
                    Console.Write("Enter deposit amount: ");
                    string depInput = Console.ReadLine();

                    if (!int.TryParse(depInput, out int deposit) || deposit <= 0)
                    {
                        Console.WriteLine("Invalid amount!");
                        break;
                    }

                    balance += deposit;
                    totalDeposits += deposit;
                    transactions++;

                    Console.WriteLine($"Deposit successful! New balance: {balance}");
                    break;

                // 💸 WITHDRAW
                case 2:
                    if (withdrawCount >= 3)
                    {
                        Console.WriteLine("Withdrawal limit reached (3 per session).");
                        break;
                    }

                    Console.Write("Enter withdrawal amount: ");
                    string witInput = Console.ReadLine();

                    if (!int.TryParse(witInput, out int withdraw) || withdraw <= 0)
                    {
                        Console.WriteLine("Invalid amount!");
                        break;
                    }

                    if (withdraw > balance)
                    {
                        Console.WriteLine("Insufficient balance!");
                        break;
                    }

                    balance -= withdraw;
                    totalWithdrawals += withdraw;
                    transactions++;
                    withdrawCount++;

                    Console.WriteLine($"Withdrawal successful! New balance: {balance}");
                    break;

                // 🧾 CHECK BALANCE
                case 3:
                    Console.WriteLine($"Current balance: {balance}");
                    break;

                // 🚪 EXIT
                case 4:
                    Console.WriteLine("Thank you for using Smart ATM!");
                    return;

                // 🔒 HIDDEN FEATURE (999)
                case 999:
                    Console.WriteLine("\n--- Admin Summary ---");
                    Console.WriteLine($"Total Deposits: {totalDeposits}");
                    Console.WriteLine($"Total Withdrawals: {totalWithdrawals}");
                    Console.WriteLine($"Number of Transactions: {transactions}");
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }
}