using QL_KCB.Domain.Entities;
using QL_KCB.Domain.Interfaces;
using QL_KCB.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QL_KCB.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IRepository<BenhNhan>? _benhNhanRepository;
        private Dictionary<string, object>? _repositories;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IRepository<BenhNhan> BenhNhanRepository => _benhNhanRepository ??= new Repository<BenhNhan>(_context);

        public IRepository<T> Repository<T>() where T : class
        {
            _repositories ??= new Dictionary<string, object>();
            var type = typeof(T).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(Repository<>);
                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(T)), _context);
                if (repositoryInstance != null)
                {
                    _repositories.Add(type, repositoryInstance);
                }
            }

            return (IRepository<T>)_repositories[type];
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
