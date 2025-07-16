using AutoMapper;
using Hotel.PRODIGY.Core.Dtos.Auth;
using Hotel.PRODIGY.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Mapping.Auth
{
	public class AuthProfile : Profile
	{
	    public	AuthProfile()
		{
			CreateMap<UserDto,User>()
				.ForMember(dest => dest.Id , option =>
				option.MapFrom((src , dest)=> dest.Id != Guid.Empty ? dest.Id : dest.Id = new Guid() ));
			CreateMap<User, UserDto>();
				
		}
	}
}
