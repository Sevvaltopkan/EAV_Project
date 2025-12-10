namespace EVA.Application.DTOClasses
{
    public class AttributeDto : BaseDto
    {
        public string AttributeName { get; set; }
        public string Description { get; set; }
        public string DataType { get; set; }
        public bool IsRequired { get; set; }
        public string Unit { get; set; }
        public int? CategoryId { get; set; }
    }
}

