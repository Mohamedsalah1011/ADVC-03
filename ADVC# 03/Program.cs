namespace ADVC__03
{
    public delegate string BookDelegate(Book B);
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            {
                new Book { ISBN="1", Title="C# ", Author="Ali", PublicationDate=new DateTime(2020,1,1), Price=200 },
                new Book { ISBN="4", Title="OOP", Author="Sara", PublicationDate=new DateTime(2021,5,10), Price=300 }
            };

            Console.WriteLine("=== Using User Defined Delegate ===");
            LibraryEngine.ProcessBooks(books, (BookDelegate)BookFunctions.GetTitle);

            Console.WriteLine("\n=== Using BCL Delegate (Func) ===");
            LibraryEngine.ProcessBooks(books, new Func<Book, string>(BookFunctions.GetAuthor));

            Console.WriteLine("\n=== Anonymous Method (GetISBN) ===");
            LibraryEngine.ProcessBooks(books, books[0].GetISBN);

            Console.WriteLine("\n=== Lambda Expression (GetPublicationDate) ===");
            LibraryEngine.ProcessBooks(books, books[0].GetPublicationDate);
        }
    }
}
