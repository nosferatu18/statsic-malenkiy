using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace samwork
{
    class Program
    {
        static void Main()
        {
            // кар
            Car c1 = new Car();
            Car c2 = new Car("BMW", "M5", 250);
            Car c3 = new Car("Audi", "A6", 240);

            c1.Print();
            c2.Print();
            c3.Print();
            Console.WriteLine("Машин: " + Car.GetTotal());

            

            //студент
            Student s1 = new Student();
            Student s2 = new Student("Иван");
            Student s3 = new Student("Аня", 20);
            Student s4 = new Student("Макс", 22, "ИТ", 4.5);

            s1.Print();
            s2.Print();
            s3.Print();
            s4.Print();
            Console.WriteLine("Студентов: " + Student.GetTotal());

            

            // 3
            Currency.Set(90, 98);

            Console.Write("USD: ");
            double usd = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Рубли: " + Currency.UsdToRub(usd));

            

            // продукти
            Product p = new Product("Хлеб", 50, 10);
            p.Print();

            p.Sell(2);
            Console.WriteLine("Выручка: " + Product.GetMoney());

            

            // игроки
            Player p1 = new Player("Аня");
            Player p2 = new Player("Игорь");

            p1.Add(50);
            p1.Check();

            p2.Add(70);
            p2.Check();

            p1.Print();
            p2.Print();

            Player.Record();
        }
    }

    // машина
    class Car
    {
        public string Brand;
        public string Model;
        public int Speed;

        static int count = 0;

        public Car()
        {
            Brand = "Unknown";
            Model = "Unknown";
            Speed = 0;
            count++;
        }

        public Car(string b, string m, int s)
        {
            Brand = b;
            Model = m;
            Speed = s;
            count++;
        }

        public void Print()
        {
            Console.WriteLine(Brand + " " + Model + " " + Speed);
        }

        public static int GetTotal()
        {
            return count;
        }
    }

    // студент
    class Student
    {
        public string Name;
        public int Age;
        public string Group;
        public double Avg;

        static int count = 0;

        public Student() : this("Неизвестно", 18, "-", 0) { }

        public Student(string n) : this(n, 18, "-", 0) { }

        public Student(string n, int a) : this(n, a, "-", 0) { }

        public Student(string n, int a, string g, double av)
        {
            Name = n;
            Age = a;
            Group = g;
            Avg = av;
            count++;
        }

        public void Print()
        {
            Console.WriteLine(Name + " " + Age + " " + Group + " " + Avg);
        }

        public static int GetTotal()
        {
            return count;
        }
    }

    // 4
    class Currency
    {
        static double usd;
        static double eur;

        public static void Set(double u, double e)
        {
            usd = u;
            eur = e;
        }

        public static double UsdToRub(double x)
        {
            return x * usd;
        }
    }

    // продукти
    class Product
    {
        public string Name;
        public double Price;
        public int Count;

        static double money = 0;

        public Product(string n, double p, int c)
        {
            Name = n;
            Price = p;
            Count = c;
        }

        public void Sell(int x)
        {
            if (x <= Count)
            {
                Count -= x;
                money += x * Price;
                Console.WriteLine("Продано " + x);
            }
        }

        public void Print()
        {
            Console.WriteLine(Name + " " + Price + " " + Count);
        }

        public static double GetMoney()
        {
            return money;
        }
    }

    // игрок
    class Player
    {
        public string Name;
        public int Score;

        static int max = 0;
        static string best = "";

        public Player(string n)
        {
            Name = n;
            Score = 0;
        }

        public void Add(int x)
        {
            Score += x;
        }

        public void Check()
        {
            if (Score > max)
            {
                max = Score;
                best = Name;
            }
        }

        public void Print()
        {
            Console.WriteLine(Name + " " + Score);
        }
        public static void Record()
        {
            Console.WriteLine("Рекорд: " + max + " " + best);
        }
    }

}
