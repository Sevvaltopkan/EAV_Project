namespace EVA.WebApi.ResponseModels.Products
{
    public class ProductResponseModel
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; }
        public int? CategoryId { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

