using Account_Type;
namespace TumakovDZ.Classes
{
    public class BankAccount
    {
        private string accountNumber;
        private decimal balance;
        private AccountType accountType;
        private static int accountCounter = 0;
        private System.Collections.Queue transactions = new System.Collections.Queue();
        public BankAccount()
        {
            accountNumber = GenerateAccountNumber();
            balance = 0;
            accountType = AccountType.Текущий;
        }
        public BankAccount(decimal balance)
        {
            accountNumber = GenerateAccountNumber();
            this.balance = balance;
            accountType = AccountType.Текущий;

            // Создаем начальную транзакцию для первоначального пополнения
            if (balance > 0)
            {
                AddTransaction(balance);
            }
        }
        public BankAccount(AccountType accountType)
        {
            accountNumber = GenerateAccountNumber();
            balance = 0;
            this.accountType = accountType;
        }
        public BankAccount(decimal balance, AccountType accountType)
        {
            accountNumber = GenerateAccountNumber();
            this.balance = balance;
            this.accountType = accountType;

            //транзакция для первоначального пополнения
            if (balance > 0)
            {
                AddTransaction(balance);
            }
        }
        public BankAccount(string accountNumber, decimal balance, AccountType accountType)
            {
                this.accountNumber = accountNumber;
                this.balance = balance;
                this.accountType = accountType;
            if (balance > 0)
                {
                    AddTransaction(balance);
                }
            }
            private void AddTransaction(decimal amount)
            {
                BankTransaction transaction = new BankTransaction(amount);
                transactions.Enqueue(transaction);
            }
            public bool Withdraw(decimal amount)
            {
                if (amount > 0 && amount <= balance)
                {
                    balance -= amount;
                    //Транзакция на снятие (отрицательная сумма)
                    AddTransaction(-amount);
                    Console.WriteLine($"Со счета снято {amount} \nНовый баланс: {balance}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"Недостаточно средств на счете для снятия \nТекущий баланс: {balance}");
                    return false;
                }
            }
            public void AddMoney(decimal amount)
            {
                if (amount > 0)
                {
                    balance += amount;
                    //транзакция на пополнение (положительная сумма)
                    AddTransaction(amount);
                    Console.WriteLine($"На счет внесено {amount} \nНовый баланс: {balance}");
                }
                else
                {
                    Console.WriteLine("Сумма пополнения должна быть положительной");
                }
            }
            public void PrintTransactionHistory()
            {
                Console.WriteLine($"\n=== ИСТОРИЯ ТРАНЗАКЦИЙ СЧЕТА {accountNumber} ===");

                if (transactions.Count == 0)
                {
                    Console.WriteLine("Транзакции отсутствуют");
                    return;
                }

                int transactionNumber = 1;
                foreach (BankTransaction transaction in transactions)
                {
                    Console.WriteLine($"{transactionNumber}. {transaction}");
                    transactionNumber++;
                }

                Console.WriteLine($"Всего операций: {transactions.Count}");
            }
            public int GetTransactionCount()
            {
                return transactions.Count;
            }
            private string GenerateAccountNumber()
            {
                accountCounter++;
                return $"{accountCounter}";
            }
            public static void IncreaseCounter()
            {
                accountCounter++;
            }
            public static bool Transfer(BankAccount fromAccount, BankAccount toAccount, decimal amount)
            {
                if (fromAccount == null || toAccount == null)
                {
                    Console.WriteLine("Ошибка: один из счетов не существует");
                    return false;
                }
                if (amount <= 0)
                {
                    Console.WriteLine("Сумма перевода должна быть положительной");
                    return false;
                }
                if (fromAccount.Withdraw(amount))
                {
                    toAccount.AddMoney(amount);
                    Console.WriteLine($"Успешно переведено {amount} со счета {fromAccount.accountNumber} на счет {toAccount.accountNumber}");
                    return true;
                }
                else
                {
                    Console.WriteLine($"Не удалось перевести {amount} со счета {fromAccount.accountNumber} на счет {toAccount.accountNumber}");
                    return false;
                }
            }
            public string GetAccountNumber() => accountNumber;
            public decimal GetBalance() => balance;
            public AccountType GetAccountType() => accountType;
            public void PrintAccountInfo()
            {
                Console.WriteLine("\n===ИНФОРМАЦИЯ О БАНКОВСКОМ СЧЁТЕ===");
                Console.WriteLine($"Номер счета: {accountNumber}");
                Console.WriteLine($"Баланс: {balance}");
                Console.WriteLine($"Тип счета: {accountType}");
                Console.WriteLine($"Количество транзакций: {GetTransactionCount()}");
            }
        }
    }

