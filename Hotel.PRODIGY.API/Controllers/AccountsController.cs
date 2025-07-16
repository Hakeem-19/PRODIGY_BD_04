using AutoMapper;
using Hotel.PRODIGY.Core.Dtos.Auth;
using Hotel.PRODIGY.Core.Entities.Identity;
using Hotel.PRODIGY.Core.Services.Contract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.PRODIGY.API.Controllers
{

	public class AccountsController : BaseController
	{
		private readonly IUserServices _user;
		private readonly IMapper _mapper;

		public AccountsController(IUserServices user, IMapper mapper)
		{
			_user = user;
			_mapper = mapper;
		}

		[HttpPost("AddUser")]
		public async Task<IActionResult> AddUsers(UserDto userd)
		{
			if (userd == null) BadRequest();

			var user= _mapper.Map<User>(userd);


		  var added= await _user.AddUserAsync(user);

			return Ok(added) ;
		}
		[HttpPut("EditUser")]
		public async Task<IActionResult> EditUsers(User user)
		{
			if (user == null) BadRequest();

			var Updated = await _user.UpdateUserAsync(user);

			return Ok(Updated);
		}
		[HttpGet("Users")]
		public async Task<IActionResult> GetAllUsers()
		{
			var users = await  _user.GetAllUsers() ;
			if (!users.Any()) BadRequest(); // return BadRequest if ther is no Users in DB
			return Ok(users);
		}
		[HttpGet("User")]
		public async Task<IActionResult> GetAllUsers(Guid id)
		{
			var user = await _user.GetUserById(id);
			if (user is null) BadRequest(); // return BadRequest if ther is no User Matching this (id) in DB
			return Ok(user);
		}
		[HttpDelete("DeleteUser")]
		public async Task<IActionResult>  DeleteUsers(User user)
		{
			if (user == null) BadRequest();

			 await _user.DeleteUserAsync(user);

			return Ok($"User {user.Name } Deleted");

		}



	}
}
