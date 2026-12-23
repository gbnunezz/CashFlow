using AutoMapper;
using CashFlow.Communication.Requests;
using CashFlow.Communication.Response;
using CashFlow.Domain.Entities;

namespace CashFlow.Application.Mapper;

public sealed class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<RequestRegisterUserJson, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Role, opt => opt.Ignore())
            .ForMember(dest => dest.UserIdentifier, opt => opt.Ignore())
            .ForMember(dest => dest.Password, opt => opt.Ignore());

        CreateMap<User, ResponseRegisterUserJson>()
            .ForMember(dest => dest.Token, opt => opt.Ignore());
    }
}