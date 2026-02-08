namespace ComputerBrand.Models
{
    public class Computer
    {
        public Guid Id { get; set; }=Guid.NewGuid();
        public string Name { get; set; }=string.Empty;
        public string Type { get; set; }=string.Empty;
        public string Gpu { get; set; } = string.Empty;
        public string Cpu { get; set; } = string.Empty;
        public int Ram { get; set; }
        public int VRam { get; set; }
        public string Processor { get; set; } = string.Empty;
        public int Storage { get; set; }
        public string StorageType { get; set; }= string.Empty;
        public DateTime CreationTime { get; set; } = DateTime.UtcNow;
        public Guid BrandId { get; set; }
        public Brand Brand { get; set; }
    }
}
