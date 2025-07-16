using Hotel.PRODIGY.Core;
using Hotel.PRODIGY.Core.Entities;
using Hotel.PRODIGY.Core.Repositories.Contract;
using Hotel.PRODIGY.Repository.Data.Context;
using Hotel.PRODIGY.Repository.Repository;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Repository
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly HotleIdentityDBContext _dBContext;
		private readonly Hashtable repositories;
		public UnitOfWork(HotleIdentityDBContext dBContext)
		{
			_dBContext = dBContext;
			repositories = new Hashtable();
		}
		public async Task<int> CompleteAsync()
		=> await _dBContext.SaveChangesAsync();

		public IGenaricRepository<TEntity, TKey> Repoitories<TEntity, TKey>() where TEntity : BaseEntity<TKey>
		{
			var type = typeof(TEntity).Name;
			if (!repositories.ContainsKey(type))
			{
				var repository = new GenaricRepository<TEntity, TKey>(_dBContext);
				repositories.Add(type, repository);
			}
			return repositories[type] as IGenaricRepository<TEntity, TKey>;
		}
	}
}
