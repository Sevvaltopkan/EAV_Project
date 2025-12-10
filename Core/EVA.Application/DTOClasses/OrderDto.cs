namespace EVA.Application.DTOClasses
{
    public class OrderDto : BaseDto
    {
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string ShippingAddress { get; set; }
        public string OrderStatus { get; set; }
        public int? AppUserId { get; set; }
    }
}

