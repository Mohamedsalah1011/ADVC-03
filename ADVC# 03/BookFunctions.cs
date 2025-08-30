namespace ADVC__03
{
    public static class BookFunctions
    {

        public static string? GetTitle(Book B) => B.Title;


        public static string? GetAuthor(Book B) => B.Author;

        public static string? GetPrice(Book B) => B.Price.ToString("C");
    }
}
