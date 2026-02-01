using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence.Mongo;

namespace Infrastructure.Persistence.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly MongoContext _context;

        public AccountRepository(MongoContext context)
        {
            _context = context;
        }

        public async Task<Account?> GetByAccountNumberAsync(string accountNumber)
        {
            return await _context.Accounts
                .Find(x => x.AccountNumber == accountNumber)
                .FirstOrDefaultAsync();
        }
    }
}
