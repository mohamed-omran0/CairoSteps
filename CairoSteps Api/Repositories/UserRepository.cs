using AutoMapper;
using CairoSteps_Api.Data;
using CairoSteps_Api.Model.Domain;
using CairoSteps_Api.Model.DTO;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CairoSteps_Api.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppAuthDbContext db;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IMapper mp;
        private readonly IConfiguration configuration;

        public UserRepository(AppAuthDbContext db, UserManager<ApplicationUser> userManager, IMapper mp,IConfiguration configuration)
        {
            this.db = db;
            this.userManager = userManager;
            this.mp = mp;
            this.configuration = configuration;
        }
        public async Task<bool> IsUniqueUserAsync(string UserName)
        {
            var user = await db.ApplicationUsers.FirstOrDefaultAsync(x => x.UserName == UserName);
            if (user == null)
            {
                return true;
            }
            return false;
        }

        public async Task<string> LoginAsync(LoginRequestDto dto)
        {
            var user = await db.ApplicationUsers.FirstOrDefaultAsync(x => x.UserName.ToLower() == dto.UserName.ToLower());
            if (user == null) return null;
            bool isValid = await userManager.CheckPasswordAsync(user, dto.Password);
            if (!isValid) return null;
            //Get user Roles
            var Roles = await userManager.GetRolesAsync(user);
            // create claim
            var claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.Name, dto.UserName));
            foreach (var role in Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            // now create Token
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                configuration["Jwt:Issuer"],
                configuration["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<UserDto> RegisterAsync(RegesterRequestDto dto)
        {
            if (!await IsUniqueUserAsync(dto.UserName))
            {
                return null;
            }
            var user = new ApplicationUser
            {
                UserName = dto.UserName,
                Name = dto.Name,
                Email = dto.UserName,
                NormalizedEmail = dto.UserName
            };
            var res = await userManager.CreateAsync(user, dto.Password);
            if (res.Succeeded)
            {

                if (dto.Roles == null || !dto.Roles.Any())
                {
                    await userManager.AddToRoleAsync(user, "User");
                }
                else
                {
                    try
                    {
                        await userManager.AddToRolesAsync(user, dto.Roles);
                    }
                    catch
                    {
                        return null;
                    }       
                }
                return mp.Map<UserDto>(user);
            }
            return null;
        }
    }
}
