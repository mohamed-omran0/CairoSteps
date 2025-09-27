using CairoSteps_Api.Model.DTO;
using Microsoft.AspNetCore.Identity.Data;

namespace CairoSteps_Api.Repositories
{
    public interface IUserRepository
    {
        public Task<bool> IsUniqueUserAsync(string UserName);
        public Task<UserDto> RegisterAsync(RegesterRequestDto dto);
        public Task<string> LoginAsync(LoginRequestDto dto);
    }
}
