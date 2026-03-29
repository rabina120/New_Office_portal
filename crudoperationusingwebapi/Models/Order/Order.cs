using System.ComponentModel.DataAnnotations;

namespace crudoperationusingwebapi.Models.Order
{
    public class Order
    {

        [Required(ErrorMessage = "Customer ID is required.")]
        public int CustomerId { get; set; }
        [Required(ErrorMessage = "Billing Address ID is required.")]
        public int BillingAddressId { get; set; }
        [Required(ErrorMessage = "Shipping Address ID is required.")]
        public int ShippingAddressId { get; set; }
        [Required(ErrorMessage = "At least one order item is required.")]
        [MinLength(1, ErrorMessage = "At least one order item is required.")]
        public List<OrderItem> OrderItems { get; set; }
        //public int Id { get; set; }

        //public int OrderId { get; set; }

        //public int ProductId { get; set; }

        //public int Quantity { get; set; }

        //public decimal UnitPrice { get; set; }

        //public decimal Discount { get; set; }

        //public decimal TotalPrice { get; set; }

        //public virtual Order Order { get; set; } = null!;

        // public virtual Product Product { get; set; } = null!;
    }
}
