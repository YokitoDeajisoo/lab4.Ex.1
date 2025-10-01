using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Lab4
{
    class Student
    {
        private string surname;
        private DateTime birthDate;
        private string birthPlace;

        public string Surname
        {
            get { return surname; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Прiзвище не може бути порожнiм!");
                surname = value;
            }
        }

        public DateTime BirthDate
        {
            get { return birthDate; }
            set
            {
                if (value > DateTime.Now)
                    throw new Exception("Дата народження не може бути у майбутньому!");
                birthDate = value;
            }
        }

        public string BirthPlace
        {
            get { return birthPlace; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Місце народження не може бути порожнiм!");
                birthPlace = value;
            }
        }

        public Student() { }

        public Student(string surname, string birthDate, string birthPlace)
        {
            Surname = surname;
            BirthPlace = birthPlace;

            if (!DateTime.TryParseExact(birthDate, "dd:MM:yy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
            {
                throw new Exception("Некоректний формат дати! Використовуйте ДД:ММ:РР");
            }

            BirthDate = date;
        }

        public override string ToString()
        {
            return $"{Surname,-15} {BirthDate:dd.MM.yyyy,-12} {BirthPlace,-15}";
        }
    }

    class Program
    {
        static void PrintTable(List<Student> list)
        {
            Console.WriteLine($"{"Прiзвище",-15} {"Дата нар.",-12} {"Мiсце нар.",-15}");
            Console.WriteLine(new string('-', 45));
            foreach (var st in list)
                Console.WriteLine(st);
        }

        static void FindTwins(List<Student> list)
        {
            var twins = list
                .GroupBy(s => new { s.BirthDate.Day, s.BirthDate.Month })
                .Where(g => g.Count() > 1);

            if (!twins.Any())
            {
                Console.WriteLine("Двiйнят не знайдено.");
            }
            else
            {
                foreach (var group in twins)
                {
                    Console.WriteLine($"\nДата: {group.Key.Day:D2}.{group.Key.Month:D2}");
                    foreach (var st in group)
                        Console.WriteLine(st);
                }
            }
        }

        static void Main()
        {
            List<Student> students = new List<Student>()
            {
                new Student("Iваненко", "12:05:03", "Київ"),
                new Student("Петренко", "07:05:02", "Львiв"),
                new Student("Сидоренко", "12:05:01", "Харкiв"),
                new Student("Гончарук", "25:12:04", "Одеса"),
                new Student("Коваль", "01:01:02", "Полтава"),
                new Student("Мельник", "07:05:99", "Суми"),
                new Student("Шевченко", "25:12:00", "Чернiгiв"),
                new Student("Кравченко", "07:05:98", "Житомир"),
                new Student("Ткаченко", "01:01:01", "Херсон"),
                new Student("Олiйник", "12:05:97", "Вiнниця")
            };

            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1 - Вивести всiх студентiв");
                Console.WriteLine("2 - Вiдсортувати за датою народження");
                Console.WriteLine("3 - Показати двiйнят");
                Console.WriteLine("0 - Вихiд");
                Console.Write("Ваш вибiр: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PrintTable(students);
                        break;
                    case "2":
                        var sorted = students.OrderBy(s => s.BirthDate).ToList();
                        PrintTable(sorted);
                        break;
                    case "3":
                        var sortedList = students.OrderBy(s => s.BirthDate).ToList();
                        FindTwins(sortedList);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Помилка! Невiрний вибiр.");
                        break;
                }
            }
        }
    }
}
