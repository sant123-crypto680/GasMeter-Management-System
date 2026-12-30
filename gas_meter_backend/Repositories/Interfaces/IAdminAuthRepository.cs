
using gas_meter_backend.Models.Authentication;

namespace gas_meter_backend.Repositories.Interfaces
{
    public interface IAdminAuthRepository
    {
        Task<AdminUser?> GetByEmailAsync(string email);
    }
}
