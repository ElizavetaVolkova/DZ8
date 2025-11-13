using Account_Type;
using TumakovDZ.Classes;
namespace TumakovDZ
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========Упражнение 9.2==========");
            // Создаем счет с начальным балансом
            BankAccount account = new BankAccount(1000m, AccountType.Текущий);
            account.PrintAccountInfo();
            account.AddMoney(5000m);
            account.Withdraw(200m);
            account.Withdraw(-150m);
            account.AddMoney(0m);
            account.PrintTransactionHistory();
            Console.WriteLine("\n===Тестирование===");
            BankAccount account2 = new BankAccount(500m, AccountType.Сберегательный);
            BankAccount.Transfer(account, account2, 300m);
            account.PrintTransactionHistory();
            account2.PrintTransactionHistory();
            Console.WriteLine("==========Д/з 9.1==========");
            Song song1 = new Song("Люди", "Дайте танк(!)");
            Song song2 = new Song("Yesterday", "The Beatles", song1);
            Song song3 = new Song("Мать Севера", "Green Apelsin", song2);
            Song song4 = new Song("Спасибо, Родная", "Михаил Боярский", song3);
            Song[] songs = { song1, song2, song3, song4 };
            Console.WriteLine("---Информация о всех песнях---");
            for (int i = 0; i < songs.Length; i++)
            {
                Console.Write($"{i + 1}. ");
                songs[i].Print();
                Console.WriteLine($"Предыдущая песня: {songs[i].GetPrevSongInfo()}");
            }
            Console.WriteLine("\n---Сравнение песен---");
            Console.WriteLine($"Первая песня: {song1.Title()}");
            Console.WriteLine($"Вторая песня: {song2.Title()}");
            Console.WriteLine($"Песни одинаковые: {song1.Equals(song2)}");
            Song similarSong = new Song("Люди", "Дайте танк(!)");
            Console.WriteLine($"\nПервая песня и песня с такими же данными: {song1.Equals(similarSong)}");
            //Создание объекта mySong
            Console.WriteLine("\n---Создание объекта mySong---");
            Song mySong = new Song();
            mySong.Print();
            mySong.SetName("My New Song");
            mySong.SetAuthor("Me");
            Console.WriteLine("После заполнения данных:");
            mySong.Print();
            Console.WriteLine($"Название: {mySong.Title()}");
        }
    }
}

       