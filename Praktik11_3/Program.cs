using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik11_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("Бедная Лиза");
            book.Pages = 325;
            book.Info();
            book.Title = "";
            book.Title = "Краткая история";
            book.Info();
            Console.ReadLine();
        }
    }
}
