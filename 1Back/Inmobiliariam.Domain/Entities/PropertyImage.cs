namespace Inmobiliariam.Domain.Entities
{
    public class PropertyImage
    {
        public Guid IdPropertyImage { get; set; } = default!;
        public string propertyId { get; set; } = default!;
        public string File { get; set; } = default!;    
        public bool Enabled { get; set; }
    }
}