using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica13
{
    public abstract class BankAccount
    {
        public string Number;
        public string Owner;
        public decimal Balance;

        public BankAccount(string number, string owner, decimal balance = 0)
        {
            Number = number;
            Owner = owner;
            Balance = balance;
        }

        public virtual void Deposit(decimal amount)
        {
            Balance += amount;
            Console.WriteLine($"{Owner}: +{amount}. Баланс: {Balance}");
        }

        public virtual void Withdraw(decimal amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"{Owner}: -{amount}. Баланс: {Balance}");
            }
            else
            {
                Console.WriteLine($"{Owner}: Недостаточно средств");
            }
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Счет: {Number}, Владелец: {Owner}, Баланс: {Balance}");
        }
    }

    public class CheckingAccount : BankAccount
    {
        public decimal Overdraft;

        public CheckingAccount(string number, string owner, decimal overdraft, decimal balance = 0)
            : base(number, owner, balance)
        {
            Overdraft = overdraft;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= Balance + Overdraft)
            {
                Balance -= amount;
                Console.WriteLine($"{Owner}: -{amount}. Баланс: {Balance}");
            }
            else
            {
                Console.WriteLine($"{Owner}: Превышен лимит");
            }
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Овердрафт: {Overdraft}");
        }
    }

    public class SavingsAccount : BankAccount
    {
        public double InterestRate;

        public SavingsAccount(string number, string owner, double rate, decimal balance = 0)
            : base(number, owner, balance)
        {
            InterestRate = rate;
        }

        public void AddInterest()
        {
            decimal interest = Balance * (decimal)(InterestRate / 100);
            Balance += interest;
            Console.WriteLine($"{Owner}: Начислены проценты {interest}");
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Процентная ставка: {InterestRate}%");
        }
    }

    public class CreditAccount : BankAccount
    {
        public decimal CreditLimit;

        public CreditAccount(string number, string owner, decimal limit)
            : base(number, owner, -limit)
        {
            CreditLimit = limit;
        }

        public override void Deposit(decimal amount)
        {
            Balance += amount;
            if (Balance < 0)
            {
                Console.WriteLine($"{Owner}: Задолженность: {-Balance}");
            }
            else
            {
                Console.WriteLine($"{Owner}: Переплата: {Balance}");
            }
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Кредитный счет: {Number}, Владелец: {Owner}, Задолженность: {-Balance}");
        }
    }
}
