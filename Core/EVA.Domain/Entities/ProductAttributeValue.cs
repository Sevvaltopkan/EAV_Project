namespace EVA.Domain.Entities
{
    public class ProductAttributeValue : BaseEntity
    {
        public string Value { get; set; }
        public int ProductId { get; set; }
        public int AttributeId { get; set; }

        public virtual Product Product { get; set; }
        public virtual Attribute Attribute { get; set; }
    }
}

