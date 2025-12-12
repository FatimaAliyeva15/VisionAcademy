using System;
using System.Collections.Generic;
using System.Text;

namespace Core.RepositoryAbstract
{
    public interface IGenericRepository<T> where T : class, new()
    {
        void Add(T entity);
        void Delete(T entity);
        T Get(Func<T, bool>? func);
        List<T> GetAll(Func<T, bool>? func);
        int Commit();
    }
}
