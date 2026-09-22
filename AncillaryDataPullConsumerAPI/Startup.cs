using AncillaryDataPullConsumerAPI.Service.Configs;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Models.ViewModels.WBESIntegration;


namespace AncillaryDataPullConsumerAPI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddTransientServices(Configuration.GetSection("ConnectionStrings"));
            services.Configure<ShortfallRegionUsers>(Configuration.GetSection("ShortfallRegionUsers"));
            services.Configure<TrasCentralizedWbesIntegration>(Configuration.GetSection("CentralizedWbes"));
            services.Configure<TrasCentralizedWbesIntegration>(Configuration.GetSection("CentralizedWbesPull"));
            services.AddSingletonServices();
            services.AddScopedServices();
            services.AddHttpClient();
            services.AddHostedServices();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
