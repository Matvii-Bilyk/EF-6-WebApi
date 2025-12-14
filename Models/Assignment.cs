namespace MyApp.WebApi.Models
{
    public class Assignment
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public int Score { get; set; }
        public int LevelRequired { get; set; }
        public bool Completed { get; set; }
    }
}
