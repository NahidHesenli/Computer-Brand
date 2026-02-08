using ComputerBrand.Models;

namespace ComputerBrand.Dtos
{
    public class ComputerRead
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Gpu { get; set; } = string.Empty;
        public string Cpu { get; set; } = string.Empty;
        public int Ram { get; set; }
        public int VRam { get; set; }
        public string Processor { get; set; } = string.Empty;
        public int Storage { get; set; }
        public string StorageType { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
    }
}
