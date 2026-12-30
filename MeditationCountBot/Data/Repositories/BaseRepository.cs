using System.Linq.Expressions;
using MeditationCountBot.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MeditationCountBot.Data.Repositories;

/// <summary>
/// Base implementation on repository. Other extension method should be placed on the inheritance repositories.
/// </summary>
/// <typeparam name="TEntity">Entity.</typeparam>
public abstract class BaseRepository<TContext, TEntity> : IAsyncRepository<TEntity>
    where TEntity : BaseEntityModel
    where TContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BaseRepository{TEntity}"/> class.
    /// </summary>
    /// <param name="dbContext">Database context.</param>
    /// <param name="logger">Logger.</param>
    protected BaseRepository(TContext dbContext, ILogger<BaseRepository<TContext, TEntity>> logger)
    {
        DbContext = dbContext;
        Logger = logger;
    }

    /// <summary>
    /// Gets database context.
    /// </summary>
    protected TContext DbContext { get; }

    /// <summary>
    /// Gets logger.
    /// </summary>
    protected ILogger<BaseRepository<TContext, TEntity>> Logger { get; }

    /// <summary>
    /// Getting entity by primary identifier.
    /// </summary>
    /// <param name="id">ID.</param>
    /// <returns>Entity.</returns>
    public async Task<TEntity?> GetByIdAsync(int id)
    {
        return await DbContext.Set<TEntity>().FindAsync(id);
    }

    /// <summary>
    /// Getting all entities without any conditions.
    /// </summary>
    /// <returns>List of entities.</returns>
    public async Task<IList<TEntity>> ListAllAsync()
    {
        return await DbContext.Set<TEntity>().ToListAsync();
    }
    
    /// <summary>
    /// Getting all entities without any conditions.
    /// </summary>
    /// <returns>List of entities.</returns>
    public async Task<IList<TEntity>> ListAllReadOnlyAsync()
    {
        return await DbContext.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    /// <summary>
    /// Getting entities by conditions in parameter.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>List of entities.</returns>
    public async Task<IList<TEntity>> ListAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await DbContext.Set<TEntity>().Where(predicate).ToListAsync();
    }
    
    /// <summary>
    /// Getting entities by conditions in parameter.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>List of entities.</returns>
    public async Task<IList<TEntity>> ListReadOnlyAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await DbContext.Set<TEntity>().AsNoTracking().Where(predicate).ToListAsync();
    }

    /// <summary>
    /// Add new entity async.
    /// Changes will apply only when call commit in the UnitOfWork.
    /// </summary>
    /// <param name="entity">New Entity.</param>
    /// <returns>Entity.</returns>
    public async Task<TEntity> AddAsync(TEntity entity)
    {
        await DbContext.Set<TEntity>().AddAsync(entity);
        return entity;
    }

    /// <summary>
    /// Add new entity sync.
    /// Changes will apply only when call commit in the UnitOfWork.
    /// </summary>
    /// <param name="entity">New Entity.</param>
    /// <returns>Entity.</returns>
    public TEntity Add(TEntity entity)
    {
        DbContext.Set<TEntity>().Add(entity);
        return entity;
    }

    /// <summary>
    /// Update entity sync.
    /// Changes will apply only when call commit in the UnitOfWork.
    /// </summary>
    /// <param name="entity">Entity.</param>
    public void Update(TEntity entity)
    {
        DbContext.Set<TEntity>().Update(entity);
    }
    
    /// <summary>
    /// Remove entity sync.
    /// Changes will apply only when call commit in the UnitOfWork.
    /// </summary>
    /// <param name="entity">Entity.</param>
    public void Remove(TEntity entity)
    {
        DbContext.Set<TEntity>().Remove(entity);
    }

    /// <summary>
    /// Find and return entity by conditions. Be sure that entity exist.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>Found entity.</returns>
    public async Task<TEntity> FirstAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await DbContext.Set<TEntity>().FirstAsync(predicate);
    }

    /// <summary>
    /// Find and return entity by conditions.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>Found entity or default value.</returns>
    public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await DbContext.Set<TEntity>().FirstOrDefaultAsync(predicate);
    }
    
    /// <summary>
    /// Find and return entity by conditions.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>Found entity or default value.</returns>
    public async Task<TEntity?> FirstOrDefaultReadOnlyAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await DbContext.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(predicate);
    }
    
    /// <summary>
    /// Find and return entity by conditionals.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>Found entity or default value.</returns>
    public TEntity? FirstOrDefault(Expression<Func<TEntity, bool>> predicate)
    {
        return DbContext.Set<TEntity>().FirstOrDefault(predicate);
    }
    
    /// <summary>
    /// Determines whether a db contains any elements.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>true if the source sequence contains any elements; otherwise, false.</returns>
    public bool Any(Expression<Func<TEntity, bool>> predicate)
    {
        return DbContext.Set<TEntity>().Any(predicate);
    }

    /// <summary>
    /// Determines whether a db contains any elements async.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>true if the source sequence contains any elements; otherwise, false.</returns>
    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await DbContext.Set<TEntity>().AnyAsync(predicate);
    }

    /// <summary>
    /// Delete entities from range given by predicate async.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    public async Task RemoveRangeAsync(Expression<Func<TEntity, bool>> predicate)
    {
        var entities = await DbContext.Set<TEntity>().Where(predicate).ToListAsync();
        DbContext.Set<TEntity>().RemoveRange(entities);
    }

    /// <summary>
    /// Delete entities from range given by predicate async.
    /// </summary>
    /// <param name="predicate">Conditions.</param>
    public void RemoveRange(Expression<Func<TEntity, bool>> predicate)
    {
        var entities = DbContext.Set<TEntity>().Where(predicate).ToList();
        DbContext.Set<TEntity>().RemoveRange(entities);
    }

    /// <summary>
    /// Add range of entities.
    /// Changes will apply only when call commit in the UnitOfWork.
    /// </summary>
    /// <param name="entities">The entities to add.</param>
    /// <returns>ienumerable of entities.</returns>
    public IEnumerable<TEntity> AddRange(IEnumerable<TEntity> entities)
    {
        DbContext.Set<TEntity>().AddRange(entities);
        return entities;
    }

    /// <summary>
    /// Add range of entities async.
    /// Changes will apply only when call commit in the UnitOfWork.
    /// </summary>
    /// <param name="entities">The entities to add.</param>
    /// <returns>enumerable of entities.</returns>
    public async Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities)
    {
        await DbContext.Set<TEntity>().AddRangeAsync(entities);
        return entities;
    }

    /// <summary>
    /// Update or Add entity async.
    /// </summary>
    /// <param name="entity">Entity.</param>
    /// <param name="predicate">Conditions.</param>
    public async Task<TEntity> UpsertAsync(TEntity entity, Expression<Func<TEntity, bool>> predicate)
    {
        var exsistsEntity = await FirstOrDefaultAsync(predicate);
        TEntity resultEntity;
        if (exsistsEntity != null)
        {
            CopyEntity(exsistsEntity, entity);
            resultEntity = exsistsEntity;
        }
        else
        {
            var result = await DbContext.Set<TEntity>().AddAsync(entity);
            resultEntity = result.Entity;
        }

        return resultEntity;
    }

    /// <summary>
    /// Update or Add entity.
    /// </summary>
    /// <param name="entity">Entity.</param>
    /// <param name="predicate">Conditions.</param>
    public TEntity Upsert(TEntity entity, Expression<Func<TEntity, bool>> predicate)
    {
        var existsEntity = FirstOrDefault(predicate);
        TEntity resultEntity;
        if (existsEntity != null)
        {
            CopyEntity(existsEntity, entity);
            var result = DbContext.Set<TEntity>().Update(entity);
            resultEntity = result.Entity;
        }
        else
        {
            var result = DbContext.Set<TEntity>().Add(entity);
            resultEntity = result.Entity;
        }
        
        return resultEntity;
    }

    protected abstract void CopyEntity(TEntity updatedEntity, TEntity entity);
    
    /// <summary>
    /// save changes.
    /// </summary>
    public async Task SaveAsync()
    {
        await DbContext.SaveChangesAsync();
    }
    
    /// <summary>
    /// save changes.
    /// </summary>
    private void SaveChanges()
    {
        DbContext.SaveChanges();
    }
}