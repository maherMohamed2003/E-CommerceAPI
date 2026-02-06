using System.ComponentModel.DataAnnotations;

namespace E_CommerceApi.Models
{
    public class CartItem
    {
        public int CartId { get; set; }
        public Cart Cart { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity Must Be Positive!")]
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.Now;

    }
}