using crudoperationusingwebapi.Models.Order;
using System.ComponentModel.DataAnnotations;

namespace crudoperationusingwebapi.Models
{
    public class OrderCreateDTO
    {
        [Required(ErrorMessage = "Customer ID is required.")]
        public int CustomerId { get; set; }
        [Required(ErrorMessage = "Billing Address ID is required.")]
        public int BillingAddressId { get; set; }
        [Required(ErrorMessage = "Shipping Address ID is required.")]
        public int ShippingAddressId { get; set; }
        //[Required(ErrorMessage = "At least one order item is required.")]
        //[MinLength(1, ErrorMessage = "At least one order item is required.")]
        public List<OrderResponseDTO> OrderItems { get; set; }
    }
}
