using System;

namespace BookStand
{
    /// <summary>
    /// Класс, представляющий посетителя магазина
    /// </summary>
    public class Visitor
    {
        public string name;

        public static int totalVisitors = 0;

        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public Visitor()
        {
            totalVisitors++;
        }

        public Visitor(string visitorName) : this()
        {
            name = visitorName;
        }

        /// <summary>
        /// Вывод имени конкретного посетителя
        /// </summary>
        public void PrintInfo()
        {
            Console.WriteLine($"Имя посетителя: {name}");
        }

        /// <summary>
        /// метод для вывода общего количества посетителей
        /// </summary>
        public static void ShowTotalVisitors()
        {
            Console.WriteLine($"\nВсего создано посетителей: {totalVisitors}");
        }
    }
}