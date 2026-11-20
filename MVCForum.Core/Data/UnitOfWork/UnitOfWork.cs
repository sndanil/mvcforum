namespace MvcForum.Core.Data.UnitOfWork
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using Context;
    using Interfaces.Services;
    using Interfaces.UnitOfWork;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Storage;

    public partial class UnitOfWork : IUnitOfWork
    {
        private readonly MvcForumContext _context;
        private readonly IDbContextTransaction _transaction;

        public UnitOfWork(MvcForumContext context)
        {
            _context = context;
            _transaction = _context.Database.BeginTransaction();
        }

        public void AutoDetectChangesEnabled(bool option)
        {
            _context.ChangeTracker.AutoDetectChangesEnabled = option;
        }

        public void LazyLoadingEnabled(bool option)
        {
            _context.ChangeTracker.LazyLoadingEnabled = option;
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public void Commit()
        {
            _context.SaveChanges();
            _transaction.Commit();
        }

        public void Commit(List<string> cacheStartsWithToClear, ICacheService cacheService)
        {
            Commit();
            cacheService.ClearStartsWith(cacheStartsWithToClear);
        }

        public void Rollback()
        {
            _transaction.Rollback();
            _context.RollBack();
        }

        public void Dispose()
        {
            _transaction?.Dispose();
        }
    }
}
