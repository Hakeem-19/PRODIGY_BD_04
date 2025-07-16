using Hotel.PRODIGY.Core;
using Hotel.PRODIGY.Core.Dtos.Auth;
using Hotel.PRODIGY.Core.Entities.Identity;
using Hotel.PRODIGY.Core.Services.Contract;
using Hotel.PRODIGY.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Services.Users
{
	public class UserServices : IUserServices
	{
		private readonly IUnitOfWork _unitOfWork;


		public UserServices(IUnitOfWork unitOfWork )
		{
			_unitOfWork = unitOfWork;
		
		}
		public async Task<IEnumerable<User>> GetAllUsers()
		=> await	_unitOfWork.Repoitories<User, Guid>().GetAll();
		

		public async Task<User> GetUserById(Guid id)
				=> await _unitOfWork.Repoitories<User, Guid>().Get(id);

		public async Task<User> AddUserAsync(User user)
		{ 
			await _unitOfWork.Repoitories<User, Guid>().Add(user);
		  await	_unitOfWork.CompleteAsync();
			return user;
		}
		

		public async Task<User> UpdateUserAsync(User user)
        {
			await _unitOfWork.Repoitories<User, Guid>().Update(user);
			await _unitOfWork.CompleteAsync();
			return user;
		}	
		public async Task DeleteUserAsync(User user)
        {
            await _unitOfWork.Repoitories<User, Guid>().Delete(user);
		 await _unitOfWork.CompleteAsync();

		}

	}
}
