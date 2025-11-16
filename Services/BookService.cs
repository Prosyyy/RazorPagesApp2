using RazorPagesApp.Models;

namespace RazorPagesApp.Services
{
    public class BookService
    {
        private readonly List<Book> _books = new()
        {
            new Book { Title = "Война и мир", Author = "Лев Толстой", Year = 1869 },
            new Book { Title = "Преступление и наказание", Author = "Федор Достоевский", Year = 1866 },
            new Book { Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Year = 1967 },
            new Book { Title = "1984", Author = "Джордж Оруэлл", Year = 1949 },
            new Book { Title = "Улисс", Author = "Джеймс Джойс", Year = 1922 },
            new Book { Title = "Властелин колец", Author = "Дж. Р. Р. Толкин", Year = 1954 },
            new Book { Title = "Гарри Поттер и философский камень", Author = "Дж. К. Роулинг", Year = 1997 },
            new Book { Title = "Маленький принц", Author = "Антуан де Сент-Экзюпери", Year = 1943 },
            new Book { Title = "Гордость и предубеждение", Author = "Джейн Остин", Year = 1813 },
            new Book { Title = "Анна Каренина", Author = "Лев Толстой", Year = 1877 }
        };

        public List<Book> GetAllBooks()
        {
            return _books;
        }
    }
}