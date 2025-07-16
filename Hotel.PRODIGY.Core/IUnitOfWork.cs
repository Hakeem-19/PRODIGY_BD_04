using Hotel.PRODIGY.Core.Entities;
using Hotel.PRODIGY.Core.Repositories.Contract;
using System;
using Hotel.PRODIGY.Core.Entities;
using Hotel.PRODIGY.Core.Repositories.Contract;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core
{
	public  interface IUnitOfWork 
	{
		Task<int> CompleteAsync();
		IGenaricRepository<TEntity , TKey > Repoitories<TEntity, TKey>() where TEntity : BaseEntity<TKey>;
	}
}
