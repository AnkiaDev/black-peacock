namespace BlackPeacock.Shared.Models
{
    public class HomePageContent
    {
        public int Id { get; set; }
        public string HeroTitle { get; set; } = "Welcome to The Black Peacock";
        public string ArtistDescription { get; set; } = "Meet the artist...";
        // In a real app, you might store a JSON list of gallery images here
    }
}