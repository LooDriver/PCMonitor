using PCMonitor.Api.Interfaces;
using PCMonitor.Api.Providers.Linux;
using PCMonitor.Api.Providers.Linux.Interfaces;
using PCMonitor.Api.Providers.Linux.Readers;
using PCMonitor.Core.Hubs;
using PCMonitor.Core.Workers;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using LinuxPlatform = PCMonitor.Api.Providers.Linux;
using WindowsPlatform = PCMonitor.Api.Providers.Windows;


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
            services.AddSignalR().AddJsonProtocol(options =>
            {
                options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
            CurrentPlatform(services);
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
        public void CurrentPlatform(IServiceCollection services)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                services.AddSingleton<IPlatformProvider, WindowsPlatform.WindowsPlatformProvider>();
                services.AddSingleton<WindowsPlatform.MemoryMetricsProvider>();
                services.AddSingleton<WindowsPlatform.CpuMetricsProvider>();
                services.AddSingleton<WindowsPlatform.GpuMetricsProvider>();
                services.AddSingleton<WindowsPlatform.StorageMetricsProvider>();

            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                services.AddSingleton<IPlatformProvider, LinuxPlatform.LinuxPlatformProvider>();
                services.AddSingleton<ICpuTicksReader, ProcCpuTicksReader>();
                services.AddSingleton<IMemoryInfoReader, ProcMemoryInfoReader>();
                services.AddSingleton<IStorageInfoReader, ProcStorageInfoReader>();


                services.AddSingleton<LinuxPlatform.MemoryMetricsProvider>();
                services.AddSingleton<LinuxPlatform.CpuMetricsProvider>();
                services.AddSingleton<LinuxPlatform.GpuMetricsProvider>();
                services.AddSingleton<LinuxPlatform.StorageMetricsProvider>();
            }
            else
            {
                throw new PlatformNotSupportedException("Текущая система не поддерживается");
            }
        }
    }
}