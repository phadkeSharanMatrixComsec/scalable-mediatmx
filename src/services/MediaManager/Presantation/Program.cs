using Application;
using Application.Interfaces;
using Application.Services;
using Application.Services.Proxies;
using Infrastructure.Migrations;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Health;
using Yarp.ReverseProxy.LoadBalancing;

namespace Presantation
{

    internal class Program
    {

        private static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            ConfigureServices(builder);
            var app = builder.Build();
            ConfigureMiddleware(app);
            InitializeApplicationState(app);
            app.Run();
        }

        private static void ConfigureServices(WebApplicationBuilder builder)
        {
            string connectionInfo = builder.Configuration.GetConnectionString("conString") ?? string.Empty;
            builder.Services.DependencyInject(connectionInfo);

            // Add controllers to the dependency injection (DI) container.
            builder.Services.AddControllers();

            builder.Services.AddMemoryCache();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.WithOrigins("*").AllowAnyHeader().AllowAnyMethod();
                });
            });

            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
                ConnectionMultiplexer.Connect("redis:6379"));

            // Configure YARP Reverse Proxy
            builder.Services.AddReverseProxy()
                .LoadFromMemory(
                    [
                        new RouteConfig()
                        {
                            RouteId = "mediamtx",
                            ClusterId = "mediamtx",
                            Match = new RouteMatch
                            {
                                Path = "/{**catch-all}"
                            }
                        }
                    ],
                    [
                        new ClusterConfig()
                        {
                            ClusterId = "mediamtx",
                            Destinations = new Dictionary<string, DestinationConfig>
                            {
                                { "default", new DestinationConfig() { Address = "http://localhost:8080",  Health = "http://localhost:8080"} },
                            },
                            LoadBalancingPolicy = "MediamtxLoadbalancingPolicy",

                            HealthCheck = new HealthCheckConfig
                            {
                                Active = new ActiveHealthCheckConfig
                                {
                                    Enabled = true,
                                    Interval = TimeSpan.FromSeconds(1), // Health check interval
                                    Timeout = TimeSpan.FromSeconds(2),  // Timeout for each health check
                                    Path = "/metrics",                    // Health endpoint path
                                    Policy = "MediamtxHealthCheckPolicy"
                                }

                            }
                        },
                    ])
                    .AddCustomLoadBalancingPolicy()
                    .AddCustomHealthCheckPolicy();


            // builder.Services.AddSingleton<ILoadBalancingPolicy, MediamtxLoadbalancingPolicy>();

            if (builder.Environment.IsDevelopment())
            {
                // Provides automatic generation of API documentation, making it easier to understand and use the API.
                builder.Services.AddEndpointsApiExplorer();
                builder.Services.AddSwaggerGen(c =>
                {
                    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        Description = @"JWT Authorization header using the Bearer scheme. \r\n\r\n 
                                    Enter 'Bearer' [space] and then your token in the text input below.
                                    \r\n\r\nExample: 'Bearer 12345abcdef'",
                        Name = "Authorization",
                        In = ParameterLocation.Header,
                        Type = SecuritySchemeType.ApiKey,
                        Scheme = "Bearer"
                    });

                    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                },
                                Scheme = "oauth2",
                                Name = "Bearer",
                                In = ParameterLocation.Header,

                            },
                            new List<string>()
                        }
                    });
                });
            }
        }

        private static void ConfigureMiddleware(WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseCors("AllowAll");
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseRouting();  // Enables routing.
            app.UseAuthorization();

            app.MapControllers();
            app.MapReverseProxy();
        }

        private static void InitializeApplicationState(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var startupTask = scope.ServiceProvider.GetRequiredService<IStateManagementService>();
            startupTask.InitializeState();
        }
    }

}

public static class ReverseProxyExtensions
{
    public static IReverseProxyBuilder AddCustomLoadBalancingPolicy(this IReverseProxyBuilder builder)
    {
        builder.Services.AddSingleton<ILoadBalancingPolicy, MediamtxLoadbalancingPolicy>();
        return builder;
    }
}

public static class HealthCheckExtensions
{
    public static IReverseProxyBuilder AddCustomHealthCheckPolicy(this IReverseProxyBuilder builder)
    {
        builder.Services.AddSingleton<IActiveHealthCheckPolicy, MediamtxHealthCheckPolicy>();
        return builder;
    }
}