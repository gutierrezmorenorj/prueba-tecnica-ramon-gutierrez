using System.Collections;
using CleanArchitecture.PracticalTest.Application.Contracts.Data;
using CleanArchitecture.PracticalTest.Domain.Common;
using CleanArchitecture.PracticalTest.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.PracticalTest.Infrastructure.Data;

public class UnitOfWork(ContextDb dbContext) : IUnitOfWork
{
    private Hashtable? _repositories;
    private readonly ContextDb _dbContext = dbContext;

    public void Dispose()
    {
        _dbContext.Dispose();
    }

    public IBaseRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseDomainModel
    {
        _repositories ??= new Hashtable(); ;

        var type = typeof(TEntity).Name;

        if (!_repositories.ContainsKey(type))
        {
            var repositoryType = typeof(BaseRepository<>);
            var repositoryInstance =
                Activator.CreateInstance(
                    repositoryType.MakeGenericType(typeof(TEntity)),
                    _dbContext);

            _repositories.Add(type, repositoryInstance);
        }

        return (IBaseRepository<TEntity>)_repositories[type]!;
    }

    //public async Task<int> CompleteAsync()
    //{
    //    try
    //    {
    //        return await _dbContext.SaveChangesAsync();
    //    }
    //    catch (DbUpdateConcurrencyException)
    //    {
    //        foreach (var entry in _dbContext.ChangeTracker.Entries())
    //        {
    //            if (entry.State == EntityState.Modified)
    //            {
    //                // 🔹 DESCARTAMOS cambios y volvemos a cargar desde BD
    //                await entry.ReloadAsync();
    //            }
    //        }

    //        // Reintentamos guardar
    //        return await _dbContext.SaveChangesAsync();
    //    }
    //}
    public async Task<int> CompleteAsync()
    {
        return await _dbContext.SaveChangesAsync();
    }

}
