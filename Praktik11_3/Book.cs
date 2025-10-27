using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik11_3
{
    internal class Book
    {
        private string title;
        public int Pages { get; set; } = 1;
        public string Title
        {
            get => title;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Название не может быть пустым!");
                    return;
                }
                title = value;
            }
        }
        public bool IsLong => Pages > 300;
        public Book(string title)
        {
            this.title = title;
        }
        public void Info()
        {
            Console.WriteLine($"Книга: {title}, страниц: {Pages}, длинная: {(IsLong ? "да" : "нет")}");
        }
    }
}
