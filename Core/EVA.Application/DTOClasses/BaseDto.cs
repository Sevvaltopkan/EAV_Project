using EVA.Application.DTOInterfaces;
using EVA.Domain.Enums;

namespace EVA.Application.DTOClasses
{
    public abstract class BaseDto : IDto
    {
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? DeletedDate { get; set; }
        public DataStatus Status { get; set; }
    }
}

