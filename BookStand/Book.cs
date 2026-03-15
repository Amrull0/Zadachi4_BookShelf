using System;

namespace BookStand

{
    /// <summary>
    /// Класс, представляющий книгу
    /// </summary>
    public class Book
    {
        public string title = "Неизвестно";
        public string author = "Неизвестен";
        public int year;

        /// <summary>
        /// Вывод информацию о книге на консоль
        /// </summary>
        public void GetInfo()
        {
            Console.WriteLine($"«{title}», {author} ({year})");
        }
    }
}