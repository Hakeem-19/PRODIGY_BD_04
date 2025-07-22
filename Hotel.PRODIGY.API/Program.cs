
using AutoMapper;
using Hotel.PRODIGY.Core;
using Hotel.PRODIGY.Core.Dtos.Auth;
using Hotel.PRODIGY.Core.Entities.Identity;
using Hotel.PRODIGY.Core.Mapping.Auth;
using Hotel.PRODIGY.Core.Services.Contract;
using Hotel.PRODIGY.Repository;
using Hotel.PRODIGY.Repository.Data.Context;
using Hotel.PRODIGY.Services.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Hotel.PRODIGY.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<HotelDBContext>(Option =>
            {
                Option.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
            });
			builder.Services.AddAutoMapper(M => M.AddProfile(new AuthProfile()));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IUserServices, UserServices>();
			builder.Services.AddScoped<ITokenServices,TokenService>();
	     	builder.Services.AddIdentity<User, IdentityRole>()
	               .AddEntityFrameworkStores<HotelDBContext>()
	               .AddDefaultTokenProviders();

			builder.Services.AddAuthentication();
			
            builder.Services.Configure<IdentityOptions>(options =>
			{
				options.Password.RequireDigit = true;
				options.Password.RequireLowercase = true;
				options.Password.RequireUppercase = true;
				options.Password.RequiredLength = 8;
				options.Password.RequireNonAlphanumeric = true;
			});

			builder.Services.AddAuthentication(options => 
			{

				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
		    })
				   .AddJwtBearer(option =>
		     	   {
			    	option.TokenValidationParameters = new TokenValidationParameters()
				    {
					ValidateIssuer = true,
					ValidIssuer = builder.Configuration["Jwt:Issuer"],
					ValidateAudience = true,
					ValidAudience = builder.Configuration["Jwt:Audience"],
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))

				    };
			       });
		


			var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

			app.UseAuthentication();
			app.UseAuthorization();


			app.MapControllers();

            app.Run();
        }
    }
}
