namespace EVA.Application.DTOClasses
{
    public class OrderDetailDto : BaseDto
    {
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
    }
}

