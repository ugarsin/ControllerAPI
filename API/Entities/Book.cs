using System.ComponentModel.DataAnnotations;

namespace api.Entities
{
    public class Book
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public List<BookAuthor> BooksAuthors { get; set; }
    }
}
