using Microsoft.AspNetCore.Mvc;

namespace API_W5
{
    public class Product
    {
        public int Id { get; set; } 
        public string ProId { get; set; } = null!;
        public string ProName { get; set; } = null!;
        public decimal Price { get; set; }
    }
}
