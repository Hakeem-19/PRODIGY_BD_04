using Hotel.PRODIGY.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Services.Contract
{
	public interface ITokenServices
	{
		Task<string> CreateTokenAsync(User user, UserManager<User> userManager);
	}
}
