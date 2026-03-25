// Program.cs
class Program
{
    static void Main(string[] args)
    {
        Book book = new Book();
        book.title = "Мастер и Маргарита";
        book.author = "Михаил Булгаков";
        book.year = 1967;

        book.DisplayInfo();

        Console.WriteLine($"Название: {book.title}");
        Console.WriteLine($"Автор: {book.author}");
        Console.WriteLine($"Год: {book.year}");


        BankAccount account = new BankAccount();
        account.accountNumber = "123456789";

        account.Deposit(500);
        account.Withdraw(200);
        account.Withdraw(400);


        // Способ 1: с использованием new
        Point p1 = new Point();
        p1.X = 10;
        p1.Y = 20;

        // Способ 2: без использования new (обязательна инициализация полей)
        Point p2;
        p2.X = 5;
        p2.Y = 15;

        Console.WriteLine("Исходные координаты:");
        p1.PrintCoordinates();
        p2.PrintCoordinates();

        p1.Move(5, -3);

        Console.WriteLine("\nПосле перемещения p1:");
        p1.PrintCoordinates();
        p2.PrintCoordinates();
    }
}