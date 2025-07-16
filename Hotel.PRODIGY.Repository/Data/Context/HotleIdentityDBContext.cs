using Hotel.PRODIGY.Core.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Repository.Data.Context
{
	public class HotleIdentityDBContext :DbContext
	{
	  public HotleIdentityDBContext(DbContextOptions<HotleIdentityDBContext> options ) : base(options)
	  {
	  
	  }
		DbSet<User> Users { get; set; }
	}
}
