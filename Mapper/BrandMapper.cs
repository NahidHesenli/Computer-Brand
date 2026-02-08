using ComputerBrand.Dtos;
using ComputerBrand.Models;

namespace ComputerBrand.Mapper
{
    public static class BrandMapper
    {
        public static Brand toBrandCreate(this BrandCreate brand)
        {
            return new Brand
            {
                Name = brand.Name,
                Country = brand.Country,
            };
        }
        public static BrandRead toBrandRead(this Brand brand)
        {
            return new BrandRead
            {
                Id = brand.Id,
                Name = brand.Name,
                Country = brand.Country,
            };
        }
        public static void toBrandEdit(this Brand brand, BrandCreate brandedit)
        {
            brand.Name = brandedit.Name;
            brand.Country = brandedit.Country;
        }
    }
}
