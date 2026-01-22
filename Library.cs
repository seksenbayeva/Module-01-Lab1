using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HogwartsLibrary
{
    public class Library
    {
        private List<Book> _books = new List<Book>();
        private List<Reader> _readers = new List<Reader>();

        // Методы для книг
        public void AddBook(Book book) => _books.Add(book);

        public void RemoveBook(string isbn) => _books.RemoveAll(b => b.ISBN == isbn);

        // Методы для читателей
        public void RegisterReader(Reader reader) => _readers.Add(reader);

        public void RemoveReader(int id) => _readers.RemoveAll(r => r.Id == id);

        // Выдача книги
        public void TakenBooks(int readerId, string isbn)
        {
            var reader = _readers.FirstOrDefault(r => r.Id == readerId);
            var book = _books.FirstOrDefault(b => b.ISBN == isbn);

            if (reader != null && book != null && book.Copies > 0)
            {
                book.Copies--;
                reader.BorrowedBooks.Add(book);
                Console.WriteLine($"[Успех] Книга '{book.Title}' выдана {reader.Name}.");
            }
            else
            {
                Console.WriteLine("[Ошибка] Выдача невозможна: книга не найдена или закончились экземпляры.");
            }
        }

        // Возврат книги
        public void ReturnBook(int readerId, string isbn)
        {
            var reader = _readers.FirstOrDefault(r => r.Id == readerId);
            var book = reader?.BorrowedBooks.FirstOrDefault(b => b.ISBN == isbn);

            if (book != null)
            {
                book.Copies++;
                reader.BorrowedBooks.Remove(book);
                Console.WriteLine($"[Возврат] Книга '{book.Title}' возвращена в библиотеку.");
            }
        }

        public List<Book> GetAllBooks() => _books;
    }
}