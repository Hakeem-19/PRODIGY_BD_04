using Hotel.PRODIGY.Core.Entities.Identity;
using Hotel.PRODIGY.Core.Services.Contract;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.PRODIGY.Services.Users
{
	public class TokenService : ITokenServices
	{
		private readonly IConfiguration _configuration;

		public TokenService(IConfiguration configuration)
		{
			_configuration = configuration;
		}
		public async Task<string> CreateTokenAsync(User user, UserManager<User> userManager)
		{
			// 1.Header(algo , Type)
			// 2.PayLoad (Claims)
			// 3.Signature

			var AuthClaims = new List<Claim>()
			{
				new Claim(ClaimTypes.Email, user.Email),
				new Claim(ClaimTypes.Name, user.DisplayName),
	
			};

			var uRoles = await userManager.GetRolesAsync(user);
			foreach (var role in uRoles)
			{
				AuthClaims.Add(new Claim(ClaimTypes.Role, role));
			}
			var Authkey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
			var token = new JwtSecurityToken(
				issuer: _configuration["Jwt:Issuer"],
				audience: _configuration["Jwt:Audience"],
				expires: DateTime.Now.AddDays(double.Parse(_configuration["Jwt:DurationsInDays"])),
				claims: AuthClaims,
				signingCredentials: new SigningCredentials(Authkey, SecurityAlgorithms.HmacSha256Signature)
				);
			return new JwtSecurityTokenHandler().WriteToken(token);

		}
	}
}
