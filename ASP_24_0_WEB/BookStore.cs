namespace ASP_24_0_WEB
{
    public class BookStore
    {
        public static List<Book> Books {  get; set; } = new List<Book>();

        
        public static List<Book> GetAllBook()
        {
            Books.Add(new Book(1, "1984", "George Orwell", 1949));
            Books.Add(new Book(2, "Dune", "Frank Herbert", 1965));
            Books.Add(new Book(3, "Foundation", "Isaac Asimov", 1951));
            return Books;
        }
    }
}
