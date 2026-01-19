using Application.Interfaces.ISpecifications;
using Application.Interfaces;
using Infrastructure.Repositories;
using Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Application.Interfaces.IValidators;
using Application.Validators;
using Application.Interfaces.IAppServices.IPayment;
using Infrastructure.AppServices.Payment;

namespace API.Extensions
{
    public static class AppServicesExtension
    {
        public static IServiceCollection AppServices(this IServiceCollection services, IConfiguration config)
        {
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddDbContext<FlashProjectDBContext>(opt =>
            {
                opt.UseSqlServer(config.GetConnectionString("DefaultConnection"));
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(ISpecification<>), typeof(BaseSpecification<>));
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<INumbersValidator, NumbersValidator>();
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            services.AddScoped<IPayPalService, PayPalService>();

            return services;
        }
    }
}
