using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica13
{
    public class Employee
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }

        public Employee(string name, string position, decimal salary, DateTime hireDate)
        {
            Name = name;
            Position = position;
            Salary = salary;
            HireDate = hireDate;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Сотрудник: {Name}");
            Console.WriteLine($"Должность: {Position}");
            Console.WriteLine($"Зарплата: {Salary} рублей");
            Console.WriteLine($"Дата приема: {HireDate:dd.MM.yyyy}");
        }
    }

    public class Manager : Employee
    {
        public int TeamSize { get; set; }

        public Manager(string name, string position, decimal salary, DateTime hireDate, int teamSize)
            : base(name, position, salary, hireDate)
        {
            TeamSize = teamSize;
        }

        public void HoldMeeting()
        {
            Console.WriteLine($"Менеджер {Name} проводит собрание для команды из {TeamSize} человек");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Размер команды: {TeamSize} человек");
        }
    }

    public class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; }

        public Developer(string name, string position, decimal salary, DateTime hireDate, string language)
            : base(name, position, salary, hireDate)
        {
            ProgrammingLanguage = language;
        }

        public void WriteCode()
        {
            Console.WriteLine($"Разработчик {Name} пишет код на {ProgrammingLanguage}");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Язык программирования: {ProgrammingLanguage}");
        }
    }

    public class Director : Employee
    {
        public string Department { get; set; }

        public Director(string name, string position, decimal salary, DateTime hireDate, string department)
            : base(name, position, salary, hireDate)
        {
            Department = department;
        }

        public void ApproveBudget()
        {
            Console.WriteLine($"Директор {Name} утверждает бюджет отдела {Department}");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Отдел: {Department}");
        }
    }
}

