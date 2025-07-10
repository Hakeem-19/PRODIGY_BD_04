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
			CreateMap<User<string ,UserDto>,UserDto>().ReverseMap();
		}
	}
}
