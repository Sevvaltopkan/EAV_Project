namespace EVA.WebApi.RequestModels.Attributes
{
    public class CreateProductAttributeValueRequestModel
    {
        public int ProductId { get; set; }
        public int AttributeId { get; set; }
        public string Value { get; set; }
    }
}

