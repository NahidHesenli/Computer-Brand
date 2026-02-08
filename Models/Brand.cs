namespace ComputerBrand.Models
{
    public class Brand
    {
        public Guid Id { get; set; }=Guid.NewGuid();
        public string Name { get; set; }=string.Empty;
        public string Country { get; set; }=string.Empty;
        public List<Computer> Computers { get; set; } = new(); 
    }
}
