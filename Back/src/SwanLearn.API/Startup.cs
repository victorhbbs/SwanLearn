using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using SwanLearn.Persistence;
using SwanLearn.Persistence.Repositories;
using SwanLearn.Application.Services;
using SwanLearn.Domain.Interfaces;

public class Startup
{
    public IConfiguration Configuration { get; }
    public Startup(IConfiguration configuration) => Configuration = configuration;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();

        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlite(Configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IAlunoRepository, AlunoRepository>();
        services.AddScoped<IAlunoService, AlunoService>();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "SwanLearn.API", Version = "v1" });
        });

        services.AddCors(options =>
        {
            options.AddPolicy("DevCors", p =>
                p.WithOrigins("http://localhost:4200")
                 .AllowAnyHeader()
                 .AllowAnyMethod());
        });

    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "SwanLearn.API v1");
                c.RoutePrefix = "swagger";
            });
        }

        app.UseRouting();
        app.UseCors("DevCors");
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}