namespace kayipbulma.Models
{
    public class Item
    {
        // XAML tarafındaki {Binding} yapıları için gerekli alanlar
        public string Title { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }

        // ViewModel ve hata listesindeki CS0117/CS1061 hatalarını çözen ek alanlar
        public string Name { get; set; }
        public string LocationText { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Status { get; set; }
    }
}