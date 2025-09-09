using api.Data;
using api.Entities;

namespace api.Classes
{
    public class DbSeeder
    {
        public static void Seed(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if (context.Books.Any())
            { }
            else
            {
                context.Books.Add(new Book { Title = "Harry Potter and the Sorcerer's Stone" });
                context.Books.Add(new Book { Title = "Harry Potter and the Chamber of Secrets" });
                context.Books.Add(new Book { Title = "Harry Potter and the Prisoner of Azkaban" });
                context.Books.Add(new Book { Title = "Harry Potter and the Goblet of Fire" });
                context.Books.Add(new Book { Title = "Harry Potter and the Order of the Phoenix" });
                context.Books.Add(new Book { Title = "Harry Potter and the Half-Blood Prince" });
                context.Books.Add(new Book { Title = "Harry Potter and the Deathly Hollows" });
                context.Books.Add(new Book { Title = "Harry Potter and the Cursed Child" });
                context.Books.Add(new Book { Title = "The Glass Ocean" });

                context.Authors.Add(new Author { Name = "JK Rowling" });
                context.Authors.Add(new Author { Name = "Beatriz Williams" });
                context.Authors.Add(new Author { Name = "Lauren Willig" });
                context.Authors.Add(new Author { Name = "Karen White" });

                context.BooksAuthors.Add(new BookAuthor { BookId = 1, AuthorId = 1 });
                context.BooksAuthors.Add(new BookAuthor { BookId = 2, AuthorId = 1 });
                context.BooksAuthors.Add(new BookAuthor { BookId = 3, AuthorId = 1 });
                context.BooksAuthors.Add(new BookAuthor { BookId = 4, AuthorId = 1 });
                context.BooksAuthors.Add(new BookAuthor { BookId = 5, AuthorId = 1 });
                context.BooksAuthors.Add(new BookAuthor { BookId = 6, AuthorId = 1 });
                context.BooksAuthors.Add(new BookAuthor { BookId = 7, AuthorId = 1 });
                context.BooksAuthors.Add(new BookAuthor { BookId = 8, AuthorId = 1 });
                context.BooksAuthors.Add(new BookAuthor { BookId = 9, AuthorId = 2 });
                context.BooksAuthors.Add(new BookAuthor { BookId = 9, AuthorId = 3 });
                context.BooksAuthors.Add(new BookAuthor { BookId = 9, AuthorId = 4 });

                context.SaveChanges();
            }
        }
    }
}
