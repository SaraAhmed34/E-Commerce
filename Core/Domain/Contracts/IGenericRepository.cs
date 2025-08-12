using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Contracts
{
    public interface IGenericRepository<TEntity,Tkey> where TEntity : BaseEntity<Tkey> 
    {
        Task<TEntity?> GetAsync(Tkey id);
        Task<int> CountAsync(ISpecifications<TEntity> specifications);
        Task<TEntity?> GetAsync(ISpecifications<TEntity> specifications);
        Task<IEnumerable<TEntity>> GetAllAsync(bool trackChanges = false);
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity> specifications);
        void Delete(TEntity entity);
        void Update(TEntity entity);
        void Add(TEntity entity);

    }
}
