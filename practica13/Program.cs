using practica13;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace practica11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--------- Задание 1 ---------");

            Developer dev = new Developer("Анна Петрова", "Senior Developer", 150000, new DateTime(2020, 5, 15), "C#");

            Manager manager = new Manager("Иван Сидоров", "Team Lead", 200000, new DateTime(2019, 3, 10), 8);

            Director director = new Director("Петр Иванов", "Генеральный директор", 350000, new DateTime(2015, 1, 20), "IT");

            dev.DisplayInfo();
            dev.WriteCode();
            Console.WriteLine();

            manager.DisplayInfo();
            manager.HoldMeeting();
            Console.WriteLine();

            director.DisplayInfo();
            director.ApproveBudget();

            Console.WriteLine();

            Console.WriteLine("--------- Задание 2 ---------");

            CheckingAccount checking = new CheckingAccount("CHK001", "Иван Иванов", 1000);
            SavingsAccount savings = new SavingsAccount("SAV001", "Иван Иванов", 5.0);
            CreditAccount credit = new CreditAccount("CRD001", "Иван Иванов", 50000);

            checking.ShowInfo();
            savings.ShowInfo();
            credit.ShowInfo();

            checking.Deposit(500);
            checking.Withdraw(200);

            savings.Deposit(1000);
            savings.AddInterest();

            credit.Deposit(10000);
            credit.ShowInfo();

            Console.WriteLine();

            Console.WriteLine("--------- Задание 3 ---------");

            Book book = new Book("Мастер и Маргарита", "Михаил Булгаков", 1967, 480, "978-5-699-12014-7");
            Magazine magazine = new Magazine("National Geographic", "National Geographic Society", 2024, 245, "Ежемесячный");
            DVD dvd = new DVD("Интерстеллар", "Кристофер Нолан", 2014, 169, "PG-13");
            Audiobook audiobook = new Audiobook("1984", "Джордж Оруэлл", 1949, 845, "Иван Дорн");

            book.CheckOut();
            Console.WriteLine($"Книга '{book.Title}' доступна: {book.IsAvailable}");

            book.Return();
            Console.WriteLine($"Книга '{book.Title}' доступна: {book.IsAvailable}");

            Console.WriteLine();

            Console.WriteLine("--------- Задание 4 ---------");

            VideoCourse videoCourse = new VideoCourse("C# для начинающих", "Основы программирования на C#", "Иван Петров", 9900, 45, 1800);

            TextCourse textCourse = new TextCourse("Алгоритмы и структуры данных", "Изучение основных алгоритмов", "Анна Сидорова", 7500, 15, 350);

            InteractiveCourse interactiveCourse = new InteractiveCourse("Web-разработка", "Создание современных веб-приложений", "Петр Иванов", 12900, 120, "AutoCheck");

            videoCourse.DownloadVideo();
            textCourse.PrintMaterials();
            interactiveCourse.GetCertificate();

            Console.WriteLine();

            Console.WriteLine("--------- Задание 5 ---------");

            Mammal lion = new Mammal("Африканский лев", 5, "Саванна", "Мясо", "Короткая шерсть", 110);
            Bird eagle = new Bird("Беркут", 3, "Горы", "Мясо", 2.2, "На скалах");
            Reptile snake = new Reptile("Королевская кобра", 2, "Джунгли", "Мелкие животные", "Чешуя", 28.0);
            Fish shark = new Fish("Большая белая акула", 8, "Океан", "Рыба", "Плакоидная", 300);

            lion.FeedYoung();
            eagle.Fly();
            snake.BaskInSun();
            shark.Swim();

            Console.WriteLine();

            Console.ReadKey();
        }
    }
}