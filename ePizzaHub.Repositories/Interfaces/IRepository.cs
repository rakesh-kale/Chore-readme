using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePizzaHub.Repositories.Interfaces
{
    public interface IRepository<TEntity> where TEntity : class
    {
        // This is Generic(parent) repository so we can perform CRUD operation on any DB table /// query Db entities
        IEnumerable<TEntity> GetAll(); // return list of eitities
        TEntity Find(object Id);
        void Add(TEntity entity);

        void Update(TEntity entity);
        void Remove(TEntity entity);
        void Delete(object Id);

        int SaveChanges(); // commit DB changes
    }
}
