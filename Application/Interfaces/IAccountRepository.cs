using Domain.Entities;
using System.Security.Principal;

namespace Application.Interfaces
{
    public interface IAccountRepository
    {
        Task<Account?> GetByAccountNumberAsync(string accountNumber);
    }
}
