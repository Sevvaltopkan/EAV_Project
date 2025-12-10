namespace EVA.WebApi.ResponseModels.Attributes
{
    public class AttributeResponseModel
    {
        public int Id { get; set; }
        public string AttributeName { get; set; }
        public string Description { get; set; }
        public string DataType { get; set; }
        public bool IsRequired { get; set; }
        public string Unit { get; set; }
        public int? CategoryId { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

