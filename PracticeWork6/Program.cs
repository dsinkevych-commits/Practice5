using System;

namespace PracticeWork6
{
    
    public interface IAccountAdmin
    {
        void Novyi_Rakhunok(string owner);
        void Vydalyty_Rakhunok();
    }

   
    public enum OperationResult
    {
        Ok = 0,
        InvalidAmount = -1,
        InsufficientFunds = -2,
        Locked = -3
    }

    
    public abstract class BankAccount : IAccountAdmin
    {
        protected decimal Credit { get; private set; }  
        protected decimal Debit { get; private set; }  
        public decimal Balance => Credit - Debit;

        public string Owner { get; private set; }
        public bool IsClosed { get; private set; }

        public void Novyi_Rakhunok(string owner)
        {
            Owner = owner;
            Credit = 0m;
            Debit = 0m;
            IsClosed = false;
            Info($"Створено рахунок власника: {Owner}. Баланс = {Balance:0.00}");
        }

        public void Vydalyty_Rakhunok()
        {
            IsClosed = true;
            Info($"Рахунок власника {Owner} закрито. Підсумковий баланс = {Balance:0.00}");
        }

        public OperationResult Deposit(decimal amount)
        {
            if (IsClosed) return OperationResult.Locked;
            if (amount <= 0) return OperationResult.InvalidAmount;

            Credit += amount;
            Info($"Зараховано {amount:0.00}. Поточний баланс = {Balance:0.00}");
            return OperationResult.Ok;
        }

        public OperationResult Withdraw(decimal amount)
        {
            if (IsClosed) return OperationResult.Locked;
            if (amount <= 0) return OperationResult.InvalidAmount;
            if (!CanWithdraw(amount)) return OperationResult.InsufficientFunds;

            Debit += amount;
            Info($"Знято {amount:0.00}. Поточний баланс = {Balance:0.00}");
            return OperationResult.Ok;
        }

        protected abstract bool CanWithdraw(decimal amount);

        protected void Info(string message)
        {
            Console.WriteLine(message);
        }

        protected void Error(OperationResult code, decimal amount)
        {
            switch (code)
            {
                case OperationResult.InvalidAmount:
                    Console.WriteLine($"❌ Операцію не виконано: сума {amount:0.00} має бути > 0.");
                    break;
                case OperationResult.InsufficientFunds:
                    Console.WriteLine($"❌ Недостатньо коштів для {amount:0.00}. Баланс = {Balance:0.00}");
                    break;
                case OperationResult.Locked:
                    Console.WriteLine("❌ Операцію не виконано: рахунок закрито.");
                    break;
            }
        }

        
        public void PutMoney(decimal sum)
        {
            var res = Deposit(sum);
            if (res != OperationResult.Ok) Error(res, sum);
        }

        public void GetMoney(decimal sum)
        {
            var res = Withdraw(sum);
            if (res != OperationResult.Ok) Error(res, sum);
        }
    }

    
    public sealed class CurrentAccount : BankAccount
    {
        
        protected override bool CanWithdraw(decimal amount) => amount <= Balance;
    }

    
    public sealed class DepositAccount : BankAccount
    {
       
        protected override bool CanWithdraw(decimal amount)
        {
            decimal limit = Balance * 0.30m;
            return amount <= limit;
        }
    }

    class Program
    {
        static void TestAccounts()
        {
            BankAccount current = new CurrentAccount();
            current.Novyi_Rakhunok("Іван Іванов");
            current.PutMoney(6000m);
            current.GetMoney(2500m);
            current.PutMoney(1000m);
            current.GetMoney(4000m); // ок
            current.GetMoney(1000m); // помилка: недостатньо коштів
            current.Vydalyty_Rakhunok();

            Console.WriteLine(new string('-', 45));

            BankAccount deposit = new DepositAccount();
            deposit.Novyi_Rakhunok("Петро Петренко");
            deposit.PutMoney(10000m);
            deposit.GetMoney(4000m); 
            deposit.GetMoney(3000m); 
             deposit.Vydalyty_Rakhunok();
        }

        static void Main(string[] args)
        {
            TestAccounts();
            Console.ReadLine();
        }
    }
}
