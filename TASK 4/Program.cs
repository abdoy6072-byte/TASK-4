namespace TASK_4
{
    using System;
    using System.Collections.Generic;

    public class Account
    {
        protected string Name;
        protected double Balance;

        public Account(string name = "Unnamed Account", double balance = 0)
        {
            Name = name;
            Balance = balance;
        }

        public virtual bool Deposit(double amount)
        {
            if (amount <= 0)
                return false;

            Balance += amount;
            return true;
        }

        public virtual bool Withdraw(double amount)
        {
            if (amount <= 0 || amount > Balance)
                return false;

            Balance -= amount;
            return true;
        }

        public override string ToString()
        {
            return $"{Name} : Balance = {Balance}";
        }
    }

    public class SavingsAccount : Account
    {
        protected double InterestRate;

        public SavingsAccount(string name = "Unnamed Savings", double balance = 0, double interestRate = 3.0)
            : base(name, balance)
        {
            InterestRate = interestRate;
        }

        public override bool Deposit(double amount)
        {
            amount += amount * (InterestRate / 100);
            return base.Deposit(amount);
        }
    }

    public class CheckingAccount : Account
    {
        private const double Fee = 1.50;

        public CheckingAccount(string name = "Unnamed Checking", double balance = 0)
            : base(name, balance) { }

        public override bool Withdraw(double amount)
        {
            return base.Withdraw(amount + Fee);
        }
    }

    public class TrustAccount : Account
    {
        private double InterestRate;
        private int WithdrawCount;
        private const int MaxWithdrawals = 3;

        public TrustAccount(string name = "Unnamed Trust", double balance = 0, double interestRate = 3.0)
            : base(name, balance)
        {
            InterestRate = interestRate;
            WithdrawCount = 0;
        }

        public override bool Deposit(double amount)
        {
            if (amount >= 5000)
                amount += 50;

            amount += amount * (InterestRate / 100);
            return base.Deposit(amount);
        }

        public override bool Withdraw(double amount)
        {
            if (WithdrawCount >= MaxWithdrawals)
                return false;

            if (amount > Balance * 0.2)
                return false;

            WithdrawCount++;
            return base.Withdraw(amount);
        }
    }

    class Program
    {
        static void Main()
        {
            List<Account> accounts = new List<Account>
        {
            new SavingsAccount("Savings", 2000, 5),
            new CheckingAccount("Checking", 2000),
            new TrustAccount("Trust", 10000, 4)
        };

            foreach (var acc in accounts)
                Console.WriteLine(acc);

            Console.WriteLine("\nDepositing 6000...");
            foreach (var acc in accounts)
                acc.Deposit(6000);

            Console.WriteLine("\nWithdrawing 2000...");
            foreach (var acc in accounts)
                acc.Withdraw(2000);

            Console.WriteLine("\nFinal Balances:");
            foreach (var acc in accounts)
                Console.WriteLine(acc);
        }
    }

}

