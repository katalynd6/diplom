using FlowersStore.Domain.Entities;
using FlowersStore.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Infrastructure.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public BaseRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual  T GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public virtual IEnumerable<T> GetAll()
        {
            return _dbSet.Where(x => !x.IsDeleted).ToList();
        }

        public virtual IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Where(predicate).Where(x => !x.IsDeleted).ToList();
        }

        public virtual void Add(T entity)
        {
            entity.CreatedAt = DateTime.Now;
            _dbSet.Add(entity);
        }

        public virtual void AddRange(IEnumerable<T> entities)
        {
            foreach (var entity in entities)
            {
                entity.CreatedAt= DateTime.Now;
            }
            _dbSet.AddRange(entities);
        }

        public virtual void Update(T entity)
        {
            entity.UpdatedAt = DateTime.Now;
            _context.Entry(entity).State = EntityState.Modified;
        }

        public virtual void Delete(int id)
        {
            var entity=GetById(id);
            if (entity != null)
            {
                Delete(entity);
            }
        }

        public virtual void Delete(T entity)
        {
            entity.IsDeleted = true;
            entity.UpdatedAt= DateTime.Now;
            Update(entity);
        }

        public virtual bool Exists(int id)
        {
            return _dbSet.Any(x => x.Id == id && !x.IsDeleted);
        }

        public virtual int SaveChanges()
        {
            return _context.SaveChanges();
        }
    }
}
