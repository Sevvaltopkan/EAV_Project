namespace EVA.WebApi.RequestModels.Products
{
    public class CreateProductRequestModel
    {
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; }
        public int? CategoryId { get; set; }
    }
}

