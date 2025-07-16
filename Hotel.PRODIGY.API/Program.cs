
using AutoMapper;
using Hotel.PRODIGY.Core;
using Hotel.PRODIGY.Core.Dtos.Auth;
using Hotel.PRODIGY.Core.Entities.Identity;
using Hotel.PRODIGY.Core.Mapping.Auth;
using Hotel.PRODIGY.Core.Services.Contract;
using Hotel.PRODIGY.Repository;
using Hotel.PRODIGY.Repository.Data.Context;
using Hotel.PRODIGY.Services.Users;
using Microsoft.EntityFrameworkCore;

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
            builder.Services.AddDbContext<HotleIdentityDBContext>(Option =>
            {
                Option.UseSqlServer(builder.Configuration.GetConnectionString("Identity"));
            });
			builder.Services.AddAutoMapper(M => M.AddProfile(new AuthProfile()));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IUserServices, UserServices>();

			var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
