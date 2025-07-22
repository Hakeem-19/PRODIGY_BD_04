using Hotel.PRODIGY.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Repository.Data.Context
{
	public class HotelDBContext :IdentityDbContext<User>
	{
	  public HotelDBContext(DbContextOptions<HotelDBContext> options ) : base(options)
	  {
	  
	  }
		
	}
}
