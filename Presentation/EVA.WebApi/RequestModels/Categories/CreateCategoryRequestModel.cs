namespace EVA.WebApi.RequestModels.Categories
{
    public class CreateCategoryRequestModel
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public int? ParentCategoryId { get; set; }
    }
}

