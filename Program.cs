using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

class Student
{
    public string LastName;
    public DateTime BirthDate;
    public string BirthPlace;

    public Student(string lastName, string date, string place)
    {
        LastName = lastName;
        BirthDate = DateTime.ParseExact(date, "dd:MM:yy", CultureInfo.InvariantCulture);
        BirthPlace = place;
    }

    public override string ToString()
    {
        return $"{LastName,-15} {BirthDate:dd:MM:yy,-10} {BirthPlace,-20}";
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // === Зчитування даних із файлу ===
            if (!File.Exists("students.txt"))
            {
                Console.WriteLine("Файл students.txt не знайдено!");
                return;
            }

            List<Student> students = new List<Student>();

            foreach (string line in File.ReadAllLines("students.txt"))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split(';');
                if (parts.Length != 3) continue;
                students.Add(new Student(parts[0], parts[1], parts[2]));
            }

            // === Сортування ===
            var sorted = students.OrderBy(s => s.BirthDate).ToList();

            // === Вивід на екран ===
            Console.WriteLine("ТАБЛИЦЯ СТУДЕНТIВ:");
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine($"{"Прiзвище",-15} {"Дата",-10} {"Мiсце",-20}");
            Console.WriteLine("-----------------------------------------------");
            foreach (var s in sorted) Console.WriteLine(s);
            Console.WriteLine("-----------------------------------------------");

            // === Запис у sorted.txt ===
            File.WriteAllLines("sorted.txt", sorted.Select(s => s.ToString()));

            // === Пошук двійнят ===
            var twins = sorted
                .GroupBy(s => new { s.BirthDate.Day, s.BirthDate.Month })
                .Where(g => g.Count() > 1)
                .SelectMany(g => g)
                .ToList();

            if (twins.Count > 0)
            {
                Console.WriteLine("\nТАБЛИЦЯ 'ДВIЙНЯТА':");
                Console.WriteLine("-----------------------------------------------");
                foreach (var s in twins) Console.WriteLine(s);
                File.WriteAllLines("twins.txt", twins.Select(s => s.ToString()));
            }
            else
            {
                Console.WriteLine("\nДвiйнят не знайдено.");
                File.WriteAllText("twins.txt", "Двiйнят не знайдено.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }

        Console.WriteLine("\nНатисни будь-яку клавiшу для виходу...");
        Console.ReadKey();
    }
}

            }
        }
    }
}
