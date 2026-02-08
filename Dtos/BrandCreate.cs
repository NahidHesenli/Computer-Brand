using ComputerBrand.Models;

namespace ComputerBrand.Dtos
{
    public class BrandCreate
    {
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }
}
