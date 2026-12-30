using System.Linq.Expressions;

namespace MeditationCountBot.Data.Repositories;

/// <summary>
/// Interface of base async repository.
/// </summary>
/// <typeparam name="TEntity">Entity type.</typeparam>
public interface IAsyncRepository<TEntity>
    where TEntity : class
{
    /// <summary>
    /// Getting entity by primary identifier.
    /// </summary>
    /// <param name="id">ID.</param>
    /// <returns>Entity.</returns>
    Task<TEntity?> GetByIdAsync(int id);

    /// <summary>
    /// Getting all entities without any conditions.
    /// </summary>
    /// <returns>List of entities.</returns>
    Task<IList<TEntity>> ListAllAsync();

    /// <summary>
    /// Getting all entities without any conditions.
    /// </summary>
    /// <returns>List of entities.</returns>
    Task<IList<TEntity>> ListAllReadOnlyAsync();

    /// <summary>
    /// Getting entities by conditions in parameter.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>List of entities.</returns>
    Task<IList<TEntity>> ListAsync(Expression<Func<TEntity, bool>> predicate);
    
    /// <summary>
    /// Getting entities by conditions in parameter.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>List of entities.</returns>
    Task<IList<TEntity>> ListReadOnlyAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Add new entity async.
    /// Changes will apply only when call commit in the UnitOfWork.
    /// </summary>
    /// <param name="entity">New Entity.</param>
    /// <returns>Entity.</returns>
    Task<TEntity> AddAsync(TEntity entity);

    /// <summary>
    /// Add new entity sync.
    /// Changes will apply only when call commit in the UnitOfWork.
    /// </summary>
    /// <param name="entity">New Entity.</param>
    /// <returns>Entity.</returns>
    TEntity Add(TEntity entity);

    /// <summary>
    /// Update entity sync.
    /// Changes will apply only when call commit in the UnitOfWork.
    /// </summary>
    /// <param name="entity">Entity.</param>
    void Update(TEntity entity);

    /// <summary>
    /// Remove entity sync.
    /// Changes will apply only when call commit in the UnitOfWork.
    /// </summary>
    /// <param name="entity">Entity.</param>
    void Remove(TEntity entity);

    /// <summary>
    /// Find and return entity by conditions. Be sure that entity exist.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>Found entity.</returns>
    Task<TEntity> FirstAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Find and return entity by conditions.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>Found entity or default value.</returns>
    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);
    
    /// <summary>
    /// Find and return entity by conditions.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>Found entity or default value.</returns>
    Task<TEntity?> FirstOrDefaultReadOnlyAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Find and return entity by conditionals.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>Found entity or default value.</returns>
    TEntity? FirstOrDefault(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Determines whether a db contains any elements.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>true if the source sequence contains any elements; otherwise, false.</returns>
    bool Any(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Determines whether a db contains any elements async.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>true if the source sequence contains any elements; otherwise, false.</returns>
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Delete entities from range given by predicate async.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    Task RemoveRangeAsync(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Delete entities from range given by predicate async.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    void RemoveRange(Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Add range of entities.
    /// Changes will apply only when call commit in the UnitOfWork.
    /// </summary>
    /// <param name="entities">The entities to add.</param>
    /// <returns>ienumerable of entities.</returns>
    IEnumerable<TEntity> AddRange(IEnumerable<TEntity> entities);

    /// <summary>
    /// Add range of entities async.
    /// Changes will apply only when call commit in the UnitOfWork.
    /// </summary>
    /// <param name="entities">The entities to add.</param>
    /// <returns>enumerable of entities.</returns>
    Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities);

    /// <summary>
    /// Update or Add entity async.
    /// </summary>
    /// <param name="entity">Entity.</param>
    /// <param name="predicate">Conditions.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    Task<TEntity> UpsertAsync(TEntity entity, Expression<Func<TEntity, bool>> predicate);

    /// <summary>
    /// Update or Add entity.
    /// </summary>
    /// <param name="entity">Entity.</param>
    /// <param name="predicate">Conditions.</param>
    TEntity Upsert(TEntity entity, Expression<Func<TEntity, bool>> predicate);

    Task SaveAsync();
}