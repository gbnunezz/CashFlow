using AutoMapper;
using CashFlow.Application.Mapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonTestUtilities.Mapper
{
    public class MapperBuilder
    {
        public static IMapper Build()
        {
            var mapper = new MapperConfiguration(config => {
                config.AddProfile(new ExpenseProfile());
                config.AddProfile(new UserProfile());
            });

            return mapper.CreateMapper();
        }
    }
}
