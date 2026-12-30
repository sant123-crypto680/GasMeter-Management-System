
using gas_meter_backend.Models.Authentication;

namespace gas_meter_backend.Services.Interfaces
{
    public interface IAdminAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
    }
}
