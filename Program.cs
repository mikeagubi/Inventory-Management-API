
using Microsoft.EntityFrameworkCore;
using SSAB_LIA_API.Data;
using System.Text.Json.Serialization;

namespace SSAB_LIA_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            var connectionString = builder.Configuration.GetConnectionString("MyConnection");
            Console.WriteLine("Connectionstring: " + connectionString);
            builder.Services.AddDbContext<Models.MyDbContext>(options => options.UseSqlServer(connectionString));

            builder.Services.AddScoped<ProductTypeManager>();
            builder.Services.AddScoped<WarehouseManager>();
            builder.Services.AddScoped<WarehouseSlotManager>();
            builder.Services.AddScoped<ProductManager>();
            builder.Services.AddScoped<EventHistoryManager>();
            builder.Services.AddScoped<AuditLogManager>();



            // JsonStringEnumConverter gör att enum-värden skickas som text (t.ex. "Deleted")
            builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            //lalala

            app.MapControllers();

            app.Run();
        }
    }
}
