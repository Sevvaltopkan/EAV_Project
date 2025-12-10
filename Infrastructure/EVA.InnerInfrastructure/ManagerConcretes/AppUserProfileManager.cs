using AutoMapper;
using EVA.Application.DTOClasses;
using EVA.Application.ManagerInterfaces;
using EVA.Contract.RepositoryInterfaces;
using EVA.Domain.Entities;

namespace EVA.InnerInfrastructure.ManagerConcretes
{
    public class AppUserProfileManager(IAppUserProfileRepository repository, IMapper mapper) 
        : BaseManager<AppUserProfileDto, AppUserProfile>(repository, mapper), IAppUserProfileManager
    {
        private readonly IAppUserProfileRepository _repository = repository;
    }
}

