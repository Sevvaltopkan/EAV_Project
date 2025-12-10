namespace EVA.Application.DTOClasses
{
    public class AppUserProfileDto : BaseDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int AppUserId { get; set; }
    }
}

