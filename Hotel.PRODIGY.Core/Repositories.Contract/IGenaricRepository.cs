using Hotel.PRODIGY.Core.Entities;
using Hotel.PRODIGY.Core.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Core.Repositories.Contract
{
	public interface IGenaricRepository<T,TK> where T : BaseEntity<TK>
	{
		public Task<IEnumerable<T>> GetAll();
		public Task<T> Get(TK id);
		public Task Add(T Entity);
		public Task Update(T Entity);
		public Task Delete(T Entity);
	}
}
