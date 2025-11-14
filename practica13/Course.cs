using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica13
{
    public abstract class Course
    {
        public string Title { get; protected set; }
        public string Description { get; protected set; }
        public string Author { get; protected set; }
        public decimal Price { get; protected set; }

        protected Course(string title, string description, string author, decimal price)
        {
            Title = title;
            Description = description;
            Author = author;
            Price = price;
        }

        public abstract void StartLearning();

        public virtual void DisplayCourseInfo()
        {
            Console.WriteLine($"Курс: {Title}");
            Console.WriteLine($"Описание: {Description}");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"Цена: {Price} рублей");
        }
    }

    public class VideoCourse : Course
    {
        public int VideoCount { get; private set; }
        public int TotalDuration { get; private set; }

        public VideoCourse(string title, string description, string author, decimal price,
            int videoCount, int duration) : base(title, description, author, price)
        {
            VideoCount = videoCount;
            TotalDuration = duration;
        }

        public override void StartLearning()
        {
            Console.WriteLine($"Запуск видео-курса '{Title}'");
            Console.WriteLine($"Количество видео: {VideoCount}, Общая продолжительность: {TotalDuration} минут");
        }

        public void DownloadVideo()
        {
            Console.WriteLine($"Скачивание видео материалов курса '{Title}'");
        }

        public override void DisplayCourseInfo()
        {
            base.DisplayCourseInfo();
            Console.WriteLine($"Тип: Видеокурс");
            Console.WriteLine($"Видео: {VideoCount} уроков");
            Console.WriteLine($"Продолжительность: {TotalDuration} минут");
        }
    }

    public class TextCourse : Course
    {
        public int ChapterCount { get; private set; }
        public int TextVolume { get; private set; }

        public TextCourse(string title, string description, string author, decimal price,
            int chapters, int volume) : base(title, description, author, price)
        {
            ChapterCount = chapters;
            TextVolume = volume;
        }

        public override void StartLearning()
        {
            Console.WriteLine($"Открытие текстового курса '{Title}'");
            Console.WriteLine($"Глав: {ChapterCount}, Объем: {TextVolume} страниц");
        }

        public void PrintMaterials()
        {
            Console.WriteLine($"Печать материалов курса '{Title}'");
        }

        public override void DisplayCourseInfo()
        {
            base.DisplayCourseInfo();
            Console.WriteLine($"Тип: Текстовый курс");
            Console.WriteLine($"Глав: {ChapterCount}");
            Console.WriteLine($"Объем: {TextVolume} страниц");
        }
    }

    public class InteractiveCourse : Course
    {
        public int ExerciseCount { get; private set; }
        public string CheckSystem { get; private set; }

        public InteractiveCourse(string title, string description, string author, decimal price,
            int exercises, string system) : base(title, description, author, price)
        {
            ExerciseCount = exercises;
            CheckSystem = system;
        }

        public override void StartLearning()
        {
            Console.WriteLine($"Запуск интерактивного курса '{Title}'");
            Console.WriteLine($"Упражнения: {ExerciseCount}, Система проверки: {CheckSystem}");
        }

        public void GetCertificate()
        {
            Console.WriteLine($"Выдача сертификата за курс '{Title}'");
        }

        public void SubmitExercise()
        {
            Console.WriteLine($"Отправка упражнения на проверку в системе {CheckSystem}");
        }

        public override void DisplayCourseInfo()
        {
            base.DisplayCourseInfo();
            Console.WriteLine($"Тип: Интерактивный курс");
            Console.WriteLine($"Упражнений: {ExerciseCount}");
            Console.WriteLine($"Система проверки: {CheckSystem}");
        }
    }
}
