using Hotel.PRODIGY.Core.Entities;
using Hotel.PRODIGY.Core.Repositories.Contract;
using Hotel.PRODIGY.Repository.Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Repository.Repository
{
	public class GenaricRepository<T, TK> : IGenaricRepository<T, TK> where T : BaseEntity<TK>
	{
		private readonly HotleIdentityDBContext _dBContext;

		public GenaricRepository(HotleIdentityDBContext dBContext)
		{
			_dBContext = dBContext;
		}
		public async Task <IEnumerable<T>> GetAll() 
			                            =>await	_dBContext.Set<T>().ToListAsync();

		public async Task<T> Get(TK id) =>  await _dBContext.Set<T>().FindAsync(id);

		
		public async Task Add(T Entity) =>	await _dBContext.AddAsync(Entity) ;
		
		public async Task Update(T Entity)    => _dBContext.Update(Entity) ;

		public async Task Delete(T Entity)       =>  _dBContext.Remove(Entity) ;

	}
}
