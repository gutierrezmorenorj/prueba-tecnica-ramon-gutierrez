using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace CleanArchitecture.PracticalTest.Infrastructure.Data
{
    public class ContextDbFactory : IDesignTimeDbContextFactory<ContextDb>
    {
        public ContextDb CreateDbContext(string[] args)
        {
            var settingsPath =
                @"C:\Users\rjgut\Documents\pruebatecnicaback\prueba-tecnica-ramon-gutierrez\prueba-tecnica-ramon-gutierrez\CleanArchitecture.PracticalTest.API\appsettings.json";

            var configuration = new ConfigurationBuilder()
                .AddJsonFile(settingsPath, optional: false)
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<ContextDb>();
            optionsBuilder.UseNpgsql(
                configuration.GetConnectionString("ContextDb"));

            return new ContextDb(optionsBuilder.Options);
        }
    }
}
