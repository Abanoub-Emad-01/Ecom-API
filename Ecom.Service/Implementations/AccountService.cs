using Ecom.Core.Entities;
using Ecom.Models.DTOs.AccountDTOs.LoginDTOs;
using Ecom.Models.DTOs.AccountDTOs.RegisterDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _configuration;

        public AccountService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        public async Task<RegisterResponseDTO> RegisterAsync(RegisterRequestDTO dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new Exception("User with this email already exists.");

            var newUser = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                FullName = dto.FullName,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            IdentityResult result = await _userManager.CreateAsync(newUser, dto.Password);

            if (!result.Succeeded)
                throw new Exception(string.Join(", ", result.Errors));

            return new RegisterResponseDTO
            {
                UserId = newUser.Id,
                FullName = newUser.FullName,
                UserName = newUser.UserName,
                Email = newUser.Email
            };


        }

        public async Task<LoginResponseDTO> LoginAsync(LoginRequestDTO dto)
        {
            ApplicationUser userFromDb = await _userManager.FindByNameAsync(dto.UserNameOrEmail);

            if (userFromDb != null)
            {
                bool found = await _userManager.CheckPasswordAsync(userFromDb, dto.Password);

                if (found == true)
                {
                    List<Claim> userClaims = new List<Claim>();

                    #region Add Claims to Claims List for Token

                    userClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
                    userClaims.Add(new Claim(ClaimTypes.NameIdentifier, userFromDb.Id));
                    userClaims.Add(new Claim(ClaimTypes.Name, userFromDb.UserName));

                    var userRoles = await _userManager.GetRolesAsync(userFromDb);
                    foreach (var role in userRoles)
                    {
                        userClaims.Add(new Claim(ClaimTypes.Role, role));
                    }

                    #endregion

                    #region Signature Token 
                    var signInKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
                    SigningCredentials signingCred = new SigningCredentials(signInKey, SecurityAlgorithms.HmacSha256);
                    #endregion

                    #region Design Token
                    JwtSecurityToken myToken = new JwtSecurityToken
                        (
                        audience: _configuration["JWT:Audience"],
                        issuer: _configuration["JWT:Issuer"],
                        expires: DateTime.UtcNow.AddDays(
                            Convert.ToDouble(_configuration["JWT:DurationInDays"])),
                        claims: userClaims,
                        signingCredentials: signingCred
                        );
                    #endregion

                    #region Generate Token Response 
                    return new LoginResponseDTO
                        {
                            Token = new JwtSecurityTokenHandler().WriteToken(myToken),
                            Expiration = myToken.ValidTo,
                            UserId = userFromDb.Id,
                            UserName = userFromDb.UserName,
                            Email = userFromDb.Email
                        };
                    #endregion

                }
            }
            throw new Exception("Invalid username or password");
        }
    }
}