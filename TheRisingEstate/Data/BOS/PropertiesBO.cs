namespace TheRisingEstate.Data.BOS
{
    public class PropertiesBO
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Location { get; set; }
        public byte? BHK { get; set; }
        public Int16? PropertyType { get; set; }
        public string? Facing { get; set; }
        public Boolean? IsFurnished { get; set; }
        public Int16? Balconies { get; set; }
        public string? Area { get; set; }
        //public List<IFormFile>? images { get; set; }
    }
}
