namespace ADVC__03
{
    public static class LibraryEngine
    {

        public static void ProcessBooks(List<Book> bList, Func<Book, string> fPtr)
        {
            foreach (Book B in bList)
                Console.WriteLine(fPtr(B));
        }
        public static void ProcessBooks(List<Book> bList, BookDelegate fPtr)
        {
            foreach (var book in bList)
            {
                Console.WriteLine(fPtr(book));
            }
        }
    }

}
