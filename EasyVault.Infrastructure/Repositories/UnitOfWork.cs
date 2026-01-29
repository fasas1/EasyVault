using EasyVault.Domain.Entities;
using EasyVault.Domain.Interface;
using EasyVault.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyVault.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;
        private IDbContextTransaction? _transaction;

        public IUserRepository Users { get; }
        public TransactionRepository Transactions { get; }
        public IWalletRepository Wallets { get; }

        public IUserRepository UserRepository => throw new NotImplementedException();

        public IWalletRepository WalletRepository => throw new NotImplementedException();

        public ITransactionRepository TransactionRepository => throw new NotImplementedException();

        public UnitOfWork(ApplicationDbContext db)
        { 
            _db = db;
            Users = new UserRepository(_db);
            Wallets = new WalletRepository(_db);
            Transactions = new TransactionRepository(_db);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _db.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await _db.SaveChangesAsync();
                if (_transaction != null)
                    await _transaction.CommitAsync();
            }
            catch
            {
                await RollBackTransactionAsync();
                throw;
            }
        }

        public async Task RollBackTransactionAsync()
        {
            if (_transaction != null)
                await _transaction.RollbackAsync();
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _db.Dispose();
        }

    }
}
