using Hotel.PRODIGY.Core.Dtos.Auth;
using Hotel.PRODIGY.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Services.Contract
{
	public  interface IUserServices
	{
		Task<IEnumerable<User>> GetAllUsers();
		Task<User> GetUserById(Guid id);
		Task<User> AddUserAsync(User user);
		Task<User> UpdateUserAsync(User user);
		Task DeleteUserAsync(User user);

	}
}
