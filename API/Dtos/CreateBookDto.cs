namespace api.Dtos
{
    public class CreateBookDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<int> AuthorIds { get; set; }
    }
}
