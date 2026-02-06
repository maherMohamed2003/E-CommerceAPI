using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.Models
{
    public class OrderItem
    {
        public int OrderId { get; set; }    
        public Order Order { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        [Range(1,int.MaxValue, ErrorMessage = "Quantity Must Be Positive!")]
        public int Quantity { get; set; }
        public decimal Price { get; set; }

    }
}