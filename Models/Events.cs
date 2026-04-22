namespace EventOrganisingPractice.Models
{
    public class Events
    {
        public int id { get; set; }
        public string? Title { get; set; }
        public string? Type { get; set; }
        public string? Description { get; set; }
        public DateTime Date { get; set; }
        public Events()
        {

        }
    }
}
