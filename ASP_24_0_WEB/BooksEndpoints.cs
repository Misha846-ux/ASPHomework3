using Microsoft.AspNetCore.Mvc;
using static System.Reflection.Metadata.BlobBuilder;

namespace ASP_24_0_WEB
{
    public static class BooksEndpoints
    {
        private static List<Book>? Books = BookStore.GetAllBook();
        public static string GetBookId([FromRoute] int id)
        {
            Book? book = Books.FirstOrDefault(x => x.Id == id);
            if (book != null)
            {
                return book.ToString();
            }
            else
            {
                return "Book not found";
            }

        }
        public static ICollection<Book> GetAllBooks()
        {
            return Books;
        }

        public static IResult Search(string? title, string? author)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return Results.BadRequest("Parameter 'title' is required");
            }
            var query = Books.Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(author))
            {
                query = query.Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase));
            }

            return Results.Ok(query.ToList());
        }

        public static IEndpointRouteBuilder MapBooksEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/books", GetAllBooks);

            // обмеження id:int
            app.MapGet("/api/books/{id:int}", GetBookId);

            app.MapGet("/api/books/search", Search);

            return app;
        }
    }
}
