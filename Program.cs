using System;
using HogwartsLibrary;

class Program
{
    static void Main()
    {
        Library library = new Library();

        // 1. Тест: Добавление книг
        Console.WriteLine("--- Шаг 1: Каталог библиотеки ---");
        library.AddBook(new Book("Гарри Поттер", "Дж. Роулинг", "977-7", 2));
        library.AddBook(new Book("Зелья", "Снейп", "555-5", 1));
        PrintStatus(library);

        // 2. Тест: Регистрация читателей
        library.RegisterReader(new Reader("Гермиона", 1));
        library.RegisterReader(new Reader("Рон", 2));

        // 3. Тест: Выдача книг
        Console.WriteLine("\n--- Шаг 2: Выдача книг ---");
        library.TakenBooks(1, "977-7"); // Гермиона берет ГП
        library.TakenBooks(2, "977-7"); // Рон берет ГП (последний экземпляр)
        library.TakenBooks(1, "555-5"); // Гермиона берет Зелья

        PrintStatus(library);

        // 4. Тест: Попытка взять отсутствующую книгу
        Console.WriteLine("\n--- Шаг 3: Проверка доступности ---");
        Console.WriteLine("Невилл пытается взять ГП (которого больше нет)...");
        library.TakenBooks(3, "977-7");

        // 5. Тест: Возврат книги
        Console.WriteLine("\n--- Шаг 4: Возврат книги ---");
        library.ReturnBook(1, "977-7");
        PrintStatus(library);

        Console.WriteLine("\nТестирование завершено. Нажмите любую клавишу...");
        Console.ReadKey();
    }

    static void PrintStatus(Library lib)
    {
        Console.WriteLine("\nТекущий каталог:");
        foreach (var book in lib.GetAllBooks())
        {
            Console.WriteLine($"- {book.Title} (ISBN: {book.ISBN}) | Доступно: {book.Copies} шт.");
        }
    }
}

