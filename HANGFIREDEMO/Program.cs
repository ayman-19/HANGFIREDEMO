using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;

namespace HANGFIREDEMO;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<AppDbContext>(cfg =>
            cfg.UseNpgsql(builder.Configuration.GetConnectionString("Hangfire"))
        );

        builder.Services.AddHangfire(config =>
        {
            config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UsePostgreSqlStorage(options =>
                {
                    options.UseNpgsqlConnection(
                        builder.Configuration.GetConnectionString("Hangfire")
                    );
                });
        });
        builder.Services.AddHangfireServer(options =>
        {
            options.CancellationCheckInterval = TimeSpan.FromSeconds(5);
        });

        builder.Services.AddSwaggerGen();

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseAuthorization();

        app.MapControllers();
        app.UseHangfireDashboard("/hangfire");

        app.Run();
    }
}
