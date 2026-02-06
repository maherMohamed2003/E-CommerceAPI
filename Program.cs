
using System;
using E_CommerceApi.Authentication;
using E_CommerceApi.Data;
using E_CommerceApi.Filters;
using E_CommerceApi.Middlewares;
using E_CommerceApi.Services.Cart;
using E_CommerceApi.Services.Product;
using E_CommerceApi.Validator.ProductDTOsValidators;
using E_CommerceApi.Validator.UserDTOsValidators;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace E_CommerceApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddControllers( op =>
            {
                op.Filters.Add<LogActivityFilter>();
            }).AddFluentValidation(x => 
            {
                x.RegisterValidatorsFromAssemblyContaining<AddUserValidator>();
                x.RegisterValidatorsFromAssemblyContaining<UpdateUserValidator>();
                x.RegisterValidatorsFromAssemblyContaining<AddProductValidator>();
            });
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<AppDbContext>();
            builder.Services.AddHttpContextAccessor(); 
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICartServices, CartServices>();
            builder.Services.AddAuthentication("Basic")
                .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandller>("Basic", null);
            var Jwt = builder.Configuration.GetSection("Jwt").Get<JWT>();
            builder.Services.AddSingleton(Jwt);
            builder.Services.AddAuthentication()
                .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    options.SaveToken = true;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = Jwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = Jwt.Audience,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(Jwt.Key)),
                    };
                });
            builder.Services.AddAuthorization();
            var app = builder.Build();
            app.UseRouting();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.MapGet("/", () => Results.Redirect("/swagger"));

            //Middlewares
            app.UseMiddleware<HandleRequestsMiddleware>();
            app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
            app.UseMiddleware<CounterMiddleware>();
            app.UseMiddleware<LoggingMiddleware>();

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();

        }
    }
}
