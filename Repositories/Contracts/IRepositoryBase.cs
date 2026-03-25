using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Contracts
{
    public interface IRepositoryBase<T>
    {
        IQueryable<T> FindAll(bool trackChanges);
        void Add(T Entity);
        void Remove(T Entity);
        void Update(T Entity);
        T? FindByCondition(Expression<Func<T, bool>> condition,bool trackchanges);
    }
}
