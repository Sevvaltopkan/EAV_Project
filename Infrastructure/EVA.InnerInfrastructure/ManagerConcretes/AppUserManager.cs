using AutoMapper;
using EVA.Application.DTOClasses;
using EVA.Application.ManagerInterfaces;
using EVA.Contract.RepositoryInterfaces;
using EVA.Domain.Entities;

namespace EVA.InnerInfrastructure.ManagerConcretes
{
    public class AppUserManager(IAppUserRepository repository, IMapper mapper) 
        : BaseManager<AppUserDto, AppUser>(repository, mapper), IAppUserManager
    {
        private readonly IAppUserRepository _repository = repository;
    }
}

