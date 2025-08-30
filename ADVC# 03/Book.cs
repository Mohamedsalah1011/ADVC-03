namespace ADVC__03
{

    public class Book
    {
        public string? ISBN { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public BookDelegate GetISBN = delegate (Book B)
        {
            return B.ISBN;
        };

        
        public Func<Book, string> GetPublicationDate = B => B.PublicationDate.ToShortDateString();
    }
}
