using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica13
{
    public abstract class Animal
    {
        protected string Species { get; set; }
        protected int Age { get; set; }
        protected string Habitat { get; set; }
        protected string Diet { get; set; }

        protected Animal(string species, int age, string habitat, string diet)
        {
            Species = species;
            Age = age;
            Habitat = habitat;
            Diet = diet;
        }

        public virtual void Eat()
        {
            Console.WriteLine($"{Species} ест: {Diet}");
        }

        public virtual void Sleep()
        {
            Console.WriteLine($"{Species} спит в {Habitat}");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Вид: {Species}");
            Console.WriteLine($"Возраст: {Age} лет");
            Console.WriteLine($"Среда обитания: {Habitat}");
            Console.WriteLine($"Рацион: {Diet}");
        }
    }

    public class Mammal : Animal
    {
        public string FurType { get; private set; }
        public int GestationPeriod { get; private set; }

        public Mammal(string species, int age, string habitat, string diet, string furType, int gestation)
            : base(species, age, habitat, diet)
        {
            FurType = furType;
            GestationPeriod = gestation;
        }

        public void FeedYoung()
        {
            Console.WriteLine($"{Species} кормит детенышей молоком");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Тип: Млекопитающее");
            Console.WriteLine($"Тип меха: {FurType}");
            Console.WriteLine($"Продолжительность беременности: {GestationPeriod} дней");
        }
    }

    public class Bird : Animal
    {
        public double Wingspan { get; private set; }
        public string NestingType { get; private set; }

        public Bird(string species, int age, string habitat, string diet, double wingspan, string nesting)
            : base(species, age, habitat, diet)
        {
            Wingspan = wingspan;
            NestingType = nesting;
        }

        public void Fly()
        {
            Console.WriteLine($"{Species} летит с размахом крыльев {Wingspan} метров");
        }

        public void BuildNest()
        {
            Console.WriteLine($"{Species} строит гнездо типа: {NestingType}");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Тип: Птица");
            Console.WriteLine($"Размах крыльев: {Wingspan} метров");
            Console.WriteLine($"Тип гнездования: {NestingType}");
        }
    }

    public class Reptile : Animal
    {
        public string SkinType { get; private set; }
        public double EnvironmentTemperature { get; private set; }

        public Reptile(string species, int age, string habitat, string diet, string skinType, double temperature)
            : base(species, age, habitat, diet)
        {
            SkinType = skinType;
            EnvironmentTemperature = temperature;
        }

        public void BaskInSun()
        {
            Console.WriteLine($"{Species} греется при температуре {EnvironmentTemperature}°C");
        }

        public void ShedSkin()
        {
            Console.WriteLine($"{Species} сбрасывает кожу типа: {SkinType}");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Тип: Рептилия");
            Console.WriteLine($"Тип кожи: {SkinType}");
            Console.WriteLine($"Температура среды: {EnvironmentTemperature}°C");
        }
    }

    public class Fish : Animal
    {
        public string ScaleType { get; private set; }
        public double HabitatDepth { get; private set; }

        public Fish(string species, int age, string habitat, string diet, string scaleType, double depth)
            : base(species, age, habitat, diet)
        {
            ScaleType = scaleType;
            HabitatDepth = depth;
        }

        public void Swim()
        {
            Console.WriteLine($"{Species} плавает на глубине до {HabitatDepth} м");
        }

        public void Migrate()
        {
            Console.WriteLine($"{Species} мигрирует в пределах {Habitat}");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Тип: Рыба");
            Console.WriteLine($"Тип чешуи: {ScaleType}");
            Console.WriteLine($"Глубина обитания: до {HabitatDepth} метров");
        }
    }
}
