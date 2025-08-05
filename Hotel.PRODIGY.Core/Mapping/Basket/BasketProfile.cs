using AutoMapper;
using Hotel.PRODIGY.Core.Dtos.Basket;
using Hotel.PRODIGY.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Mapping.Basket
{
	public class BasketProfile : Profile
	{
		public BasketProfile()
		{

			CreateMap<CustomerBasket , BasketDto>().ReverseMap();

		}
	}
}
