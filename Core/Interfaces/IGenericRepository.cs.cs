using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Mini_Erp_Usnig_asp.net.Core.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        // Get all records, with optional filtering and eager loading (Includes)
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> filter = null, string includeProperties = null);

        // Get a single record by its primary key
        Task<T> GetByIdAsync(int id);

        // Get a single record based on a condition, with optional eager loading
        Task<T> GetFirstOrDefaultAsync(Expression<Func<T, bool>> filter, string includeProperties = null);

        // Add a new record
        Task AddAsync(T entity);

        // Update an existing record
        void Update(T entity);

        // Delete a record
        void Delete(T entity);
    }
}