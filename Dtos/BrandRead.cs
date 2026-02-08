using ComputerBrand.Models;

namespace ComputerBrand.Dtos
{
    public class BrandRead
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }
}
