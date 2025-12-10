namespace EVA.WebApi.ResponseModels.Attributes
{
    public class ProductAttributeValueResponseModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int AttributeId { get; set; }
        public string AttributeName { get; set; }
        public string Value { get; set; }
        public string Unit { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

