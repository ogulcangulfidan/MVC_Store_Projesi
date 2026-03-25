using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class, new()
    {
        //Bu sadece base classta çalışmasını istiemiyorum bu class ı kalıtım alan bütün claslarda da
        // gözüksün diye protected yaptık.
        protected readonly RepositoryContext _context;

        protected RepositoryBase(RepositoryContext context)
        {
            _context = context;
        }

        public void Add(T Entity)
        {
            _context.Set<T>().Add(Entity);
        }

        public IQueryable<T> FindAll(bool trackChanges)
        {
            //Listede değişiklik varsa efcore bu listeyi izler, yoksa izlemeyi bırakır.
            return trackChanges ? _context.Set<T>(): _context.Set<T>().AsNoTracking();
        }

        public T? FindByCondition(Expression<Func<T, bool>> condition, bool trackchanges)
        {
            return trackchanges ? _context.Set<T>().Where(condition).SingleOrDefault() :
                _context.Set<T>().AsNoTracking().Where(condition).SingleOrDefault();
        }

        public void Remove(T Entity)
        {
            _context.Set<T>().Remove(Entity);
        }

        public void Update(T Entity)
        {
            _context.Set<T>().Update(Entity);
        }
    }
}
