namespace api.Entities
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<BookAuthor> BooksAuthors { get; set; }
    }
}
