using AutoMapper;
using Hotel.PRODIGY.Core.Dtos.Auth;
using Hotel.PRODIGY.Core.Entities.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.PRODIGY.API.Controllers
{
	
	public class AccountsController : BaseController
	{
		private readonly User<Guid,UserDto> _user;
		private readonly IMapper _mapper;

		public AccountsController(User<Guid,UserDto> user , IMapper mapper )
		{
			_user = user;
			_mapper = mapper;
		}

		[HttpPost("AddUser")]
		public Dictionary <Guid,UserDto> AddUsers(UserDto user) 
		{
			if (user == null)  BadRequest();


			Guid id = Guid.NewGuid();
			_user.Users.TryAdd(id, user);

			return _user.Users;
		}
		[HttpPut("EditUser")]
		public Dictionary <Guid,UserDto> EditUsers(Guid id, UserDto user) 
		{
			if (user == null || id == null )  BadRequest();
			_user.Users[id] = user;

			return _user.Users;
		}
		[HttpGet("Users")]
		public  Dictionary<Guid ,UserDto> GetAllUsers()
		{
			return _user.Users;
		}
		[HttpGet("User")]
		public  UserDto GetAllUsers(Guid id)
		{
			 var user= _user.Users[id];
			if (user == null) BadRequest();
			return user;
		}
		[HttpDelete("DeleteUser")]
		public  string DeleteUsers(Guid id)
		{
			var user = _user.Users.Remove(id);
			if (!user) BadRequest();
				return $" User : {id} is deleted ";

		}



	}
}
