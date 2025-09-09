namespace api.Dtos
{
    public class CreateAuthorDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<int> BookIds { get; set; }
    }
}
