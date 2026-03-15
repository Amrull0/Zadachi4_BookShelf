using BookStand;
using System;
using System.Windows.Forms;

namespace BookStand
{
    public partial class Form1 : Form
    {
        // Предустановленные объекты для демонстрации
        private Book book1;
        private Book book2;
        private Visitor visitor1;
        private Visitor visitor2;
        private Visitor visitor3;

        public Form1()
        {
            InitializeComponent();
            InitializeDemoData();
            DisplayInfo();
        }

        private void InitializeDemoData()
        {
            book1 = new Book();
            book1.title = "Война и мир";
            book1.author = "Лев Толстой";
            book1.year = 1869;
            book2 = new Book();
            book2.title = "Пять языков любви";
            book2.author = "Гэри Чепмен";
            book2.year = 1992;

            // Создаем трех посетителей
            visitor1 = new Visitor("Анна");
            visitor2 = new Visitor("Борис");
            visitor3 = new Visitor("Виктор");
        }

        // Отображение всей информации на форме
        private void DisplayInfo()
        {
            // Информация о книгах
            lblBook1Info.Text = $"Книга 1: «{book1.title}», {book1.author} ({book1.year})";
            lblBook2Info.Text = $"Книга 2: «{book2.title}», {book2.author} ({book2.year})";

            // Информация о посетителях
            lblVisitor1Info.Text = $"Посетитель 1: {visitor1.name}";
            lblVisitor2Info.Text = $"Посетитель 2: {visitor2.name}";
            lblVisitor3Info.Text = $"Посетитель 3: {visitor3.name}";

            // Общее количество посетителей (статическое поле)
            lblTotalVisitors.Text = $"Всего создано посетителей: {Visitor.totalVisitors}";
        }
    }
}