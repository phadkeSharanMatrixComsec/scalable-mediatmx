using Application.Interfaces;
using Application.Mapper;
using Application.Services;
using Domain.Interfaces;
using Infrastructure;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Application
{
    /// <summary>
    /// Global functionalities and logics for Application layer.
    /// </summary>
    public static class ApplicationGlobal
    {

        #region Methods

        #region Public Methods

        /// <summary>
        /// Service injection mechanism into environment.
        /// </summary>
        /// <param name="services"></param>
        public static IServiceCollection DependencyInject(this IServiceCollection services, string connectionString)
        {

            // Add Redis
            // services.AddSingleton<IConnectionMultiplexer>(sp => 
            //     ConnectionMultiplexer.Connect("redis:6379"));

            // services.AddSingleton<IRedisService, RedisService>();

            InfraCommon.RegisterDbContext(services, connectionString);
            InjectMapper(services);
            InjectRepository(services);
            InjectService(services);

            return services;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Mapper injection mechanism into environment.
        /// </summary>
        /// <param name="services"></param>
        private static void InjectMapper(IServiceCollection services)
        {
            services.AddAutoMapper(typeof(Mapping));
        }

        /// <summary>
        /// Repository injection mechanism into environment.
        /// </summary>
        /// <param name="services"></param>
        private static void InjectRepository(IServiceCollection services)
        {
            services.AddScoped<IDeviceRepository, DeviceRepository>();
            services.AddScoped<IComponentRepository, ComponentRepository>();
        }

        /// <summary>
        /// Service injection mechanism into environment.
        /// </summary>
        /// <param name="services"></param>
        private static void InjectService(IServiceCollection services)
        {

            services.AddScoped<IDeviceService, DeviceService>();
            services.AddScoped<IComponentService, ComponentService>();
            services.AddScoped<IDockerSwarmService, DockerSwarmService>();
            services.AddScoped<IMediamtxService, MediamtxService>();
            services.AddScoped<IPrometheusService, PrometheusService>();
            // services.AddScoped<IStreamManager, StreamManager>();
            services.AddScoped<IGatewayService, GatewayService>();
            // Configure Redis

            services.AddSingleton<IRedisService, RedisService>();
            services.AddScoped<IStateManagementService, StateManagementService>();
            services.AddScoped<IFailoverService, FailoverService>();

            services.AddHttpClient<IPrometheusService, PrometheusService>();
            services.AddHttpClient<IMediamtxService, MediamtxService>();
        }

        #endregion

        #endregion

    }

}
