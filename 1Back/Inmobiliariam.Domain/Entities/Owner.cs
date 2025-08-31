namespace Inmobiliariam.Domain.Entities
{
    public class Owner
    {
        public Guid IdOwner { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string Photo { get; set; } = default!;
        public DateTime Birthday { get; set; }
    }
}