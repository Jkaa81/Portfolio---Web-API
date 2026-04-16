namespace BookAPI_repetition.DTOs
{
    public class UpdateBookDto
    {
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Author { get; set; } = string.Empty;
    }
}
