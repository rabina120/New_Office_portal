using crudoperationusingwebapi.Models.Address;
using crudoperationusingwebapi.Models.Cards;

namespace crudoperationusingwebapi.Models
{
    public class CheckoutViewModel
    {
        public CartResponseDTO Cart { get; set; }
        public List<AddressModel> Addresses { get; set; }
    }
}
