using Microsoft.EntityFrameworkCore;
using PSKanban.Application.Manager.IManager;
using PSKanban.Application.Manager;
using PSKanban.data.Context;
using PSKanban.domain.Repositories;
using PSKanban.Domain.Repositories;

namespace PSKanban.api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Conexión a SQL Server
            builder.Services.AddDbContext<KanbanDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            //Registro de Managers y Repositories
            builder.Services.AddScoped<IActivitieRepository, ActivitieRepository>();
            builder.Services.AddScoped<IActivitieManager, ActivitieManager>();

            builder.Services.AddScoped<IResponsibleRepository, ResponsibleRepository>();
            builder.Services.AddScoped<IResponsibleManager, ResponsibleManager>();

            builder.Services.AddScoped<IStatusCatalogRepository, StatusCatalogRepository>();
            builder.Services.AddScoped<IStatusCatalogManager, StatusCatalogManager>();

            builder.Services.AddScoped<IImageCollectionRepository, ImageCollectionRepository>();
            builder.Services.AddScoped<IImageCollectionManager, ImageCollectionManager>();

            builder.Services.AddScoped<IImageCollectionItemRepository, ImageCollectionItemRepository>();
            builder.Services.AddScoped<IImageCollectionItemManager, ImageCollectionItemManager>();

            builder.Services.AddScoped<IGameSessionDetailsRepository, GameSessionDetailsRepository>();
            builder.Services.AddScoped<IGameSessionDetailsManager, GameSessionDetailsManager>();

            //configuration CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularApp",
                    policy => policy
                        .WithOrigins("http://localhost:4200")
                        .AllowAnyMethod()
                        .AllowAnyHeader());
            });

            // Add services to the container.
            builder.Services.AddControllers();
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
            app.UseCors("AllowAngularApp");
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}