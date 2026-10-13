using Microsoft.AspNetCore.Cors.Infrastructure;
using PCMonitor.Api.Providers;
using PCMonitor.Core.Hubs;
using PCMonitor.Core.Workers;
using System.Text.Json.Serialization;


namespace PCMonitor.Core
{
    public class Startup
    {
        private readonly IWebHostEnvironment _currentEnvironment;
        public IConfiguration _configuration { get; }


        public Startup(IConfiguration configuration, IWebHostEnvironment currentEnvironment)
        {
            _configuration = configuration;
            _currentEnvironment = currentEnvironment;
            
        }


        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews().AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
            ConfigureDependencies(services);
        }

        public virtual void ConfigureDependencies(IServiceCollection services)
        {
            services.AddSignalR();
            services.AddSingleton<MemoryMetricsProvider>();
            services.AddSingleton<CpuMetricsProvider>();
            services.AddSingleton<GpuMetricsProvider>();
            services.AddSingleton<StorageMetricsProvider>();
            services.AddHostedService<MetricsWorker>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseDefaultFiles();

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHub<MetricsHub>("/metrics");
            });
        }

    }
}