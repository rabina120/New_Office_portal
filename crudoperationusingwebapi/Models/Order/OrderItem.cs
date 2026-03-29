using crudoperationusingwebapi.Models.Address;
using System.ComponentModel.DataAnnotations;

namespace crudoperationusingwebapi.Models.Order
{
    public class OrderItem
    {

        [Required(ErrorMessage = "Product ID is required.")]
        public int ProductId { get; set; }
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
        public int Quantity { get; set; }
        //public int Id { get; set; }

        //public string OrderNumber { get; set; } = null!;

        //public DateTime OrderDate { get; set; }

        //public int CustomerId { get; set; }

        //public int BillingAddressId { get; set; }

        //public int ShippingAddressId { get; set; }

        //public decimal TotalBaseAmount { get; set; }

        //public decimal TotalDiscountAmount { get; set; }

        //public decimal? ShippingCost { get; set; }

        //public decimal TotalAmount { get; set; }

        //public int OrderStatus { get; set; }

        //public virtual AddressModel BillingAddress { get; set; } = null!;

        //public virtual ICollection<Cancellation> Cancellations { get; set; } = new List<Cancellation>();

        // public virtual Customer Customer { get; set; } = null!;

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        //public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

        public virtual AddressModel ShippingAddress { get; set; } = null!;
    }
}
