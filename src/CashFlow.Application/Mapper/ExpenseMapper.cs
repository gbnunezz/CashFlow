using AutoMapper;
using CashFlow.Communication.Requests;
using CashFlow.Communication.Response;
using CashFlow.Domain.Entities;

namespace CashFlow.Application.Mapper;

public sealed class ExpenseProfile : Profile
{
    public ExpenseProfile()
    {
        // Request -> Domain
        CreateMap<RequestExpenseJson, Expense>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.User, opt => opt.Ignore())
            .ForMember(dest => dest.UserID, opt => opt.Ignore())
            .ForMember(
                dest => dest.PaymentType,
                opt => opt.MapFrom(src => (CashFlow.Domain.Enums.PaymentType)(int)src.PaymentType));

        // Domain -> Responses
        CreateMap<Expense, ResponseRegisterExpenseJson>();

        CreateMap<Expense, ResponseShortExpenseJson>();

        CreateMap<Expense, ResponseExpenseJson>()
            .ForMember(
                dest => dest.PaymentType,
                opt => opt.MapFrom(src => (CashFlow.Communication.Enums.PaymentType)(int)src.PaymentType));
    }
}