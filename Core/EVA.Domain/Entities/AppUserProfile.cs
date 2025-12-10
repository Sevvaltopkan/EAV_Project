namespace EVA.Domain.Entities
{
    public class AppUserProfile : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int AppUserId { get; set; }

        public virtual AppUser AppUser { get; set; }
    }
}

