using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica13
{
    public abstract class LibraryItem
    {
        public string Title { get; protected set; }
        public string Author { get; protected set; }
        public int Year { get; protected set; }
        public bool IsAvailable { get; protected set; } = true;

        protected LibraryItem(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        public void CheckOut()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                Console.WriteLine($"Материал '{Title}' выдан");
            }
            else
            {
                Console.WriteLine($"Материал '{Title}' уже выдан");
            }
        }

        public void Return()
        {
            IsAvailable = true;
            Console.WriteLine($"Материал '{Title}' возвращен");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Название: {Title}");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"Год: {Year}");
            Console.WriteLine($"Доступность: {(IsAvailable ? "Доступен" : "Выдан")}");
        }
    }

    public class Book : LibraryItem
    {
        public int PageCount { get; private set; }
        public string ISBN { get; private set; }

        public Book(string title, string author, int year, int pageCount, string isbn)
            : base(title, author, year)
        {
            PageCount = pageCount;
            ISBN = isbn;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Тип: Книга");
            Console.WriteLine($"Страниц: {PageCount}");
            Console.WriteLine($"ISBN: {ISBN}");
        }
    }

    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; private set; }
        public string Frequency { get; private set; }

        public Magazine(string title, string author, int year, int issueNumber, string frequency)
            : base(title, author, year)
        {
            IssueNumber = issueNumber;
            Frequency = frequency;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Тип: Журнал");
            Console.WriteLine($"Номер выпуска: {IssueNumber}");
            Console.WriteLine($"Периодичность: {Frequency}");
        }
    }

    public class DVD : LibraryItem
    {
        public int Duration { get; private set; }
        public string Rating { get; private set; }

        public DVD(string title, string author, int year, int duration, string rating)
            : base(title, author, year)
        {
            Duration = duration;
            Rating = rating;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Тип: DVD");
            Console.WriteLine($"Продолжительность: {Duration} мин.");
            Console.WriteLine($"Рейтинг: {Rating}");
        }
    }

    public class Audiobook : LibraryItem
    {
        public int Duration { get; private set; }
        public string Narrator { get; private set; }

        public Audiobook(string title, string author, int year, int duration, string narrator)
            : base(title, author, year)
        {
            Duration = duration;
            Narrator = narrator;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Тип: Аудиокнига");
            Console.WriteLine($"Продолжительность: {Duration} минут");
            Console.WriteLine($"Диктор: {Narrator}");
        }
    }
}
