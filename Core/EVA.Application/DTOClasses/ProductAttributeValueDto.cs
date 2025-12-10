namespace EVA.Application.DTOClasses
{
    public class ProductAttributeValueDto : BaseDto
    {
        public string Value { get; set; }
        public int ProductId { get; set; }
        public int AttributeId { get; set; }
        public string AttributeName { get; set; }
        public string Unit { get; set; }
    }
}

