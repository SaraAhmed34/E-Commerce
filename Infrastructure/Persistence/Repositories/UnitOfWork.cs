namespace Persistence.Repositories
{
    public class UnitOfWork(StoreDbContext context) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = [];
        public async Task<int> SaveChangesAsync() => await context.SaveChangesAsync();
        
        public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
            var typeName = typeof(TEntity).Name;
            if(_repositories.ContainsKey(typeName))
                return (IGenericRepository<TEntity,Tkey>)_repositories[typeName];
            var repo = new GenericRepository<TEntity, Tkey>(context);
            _repositories.Add(typeName, repo);
            return repo;
        }

        public IGenericRepository<TEntity,int> GetRepository<TEntity>() where TEntity : BaseEntity<int>
        {
            var typeName = typeof(TEntity).Name;
            if (_repositories.ContainsKey(typeName))
                return (IGenericRepository<TEntity, int>)_repositories[typeName];
            var repo = new GenericRepository<TEntity, int>(context);
            _repositories.Add(typeName, repo);
            return repo;
        }

    }
}
