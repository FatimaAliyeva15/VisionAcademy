using Core.RepositoryAbstract;
using Data.DAL;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.RepositoryConcretes
{
    public class GenericReppository<T> : IGenericRepository<T> where T : class, new()
    {
        AppDbContext _appDbContext;

        public GenericReppository()
        {
            _appDbContext = new AppDbContext();
        }

        public void Add(T entity)
        {
            _appDbContext.Set<T>().Add(entity);
        }

        public int Commit()
        {
            return _appDbContext.SaveChanges();
        }

        public void Delete(T entity)
        {
            _appDbContext.Set<T>().Remove(entity);
        }

        public T Get(Func<T, bool>? func)
        {
            return func == null ?
               _appDbContext.Set<T>().FirstOrDefault() :
               _appDbContext.Set<T>().FirstOrDefault(func);
        }

        public List<T> GetAll(Func<T, bool>? func)
        {
            return func == null ?
               _appDbContext.Set<T>().ToList() :
               _appDbContext.Set<T>().Where(func).ToList();
        }
    }
}
