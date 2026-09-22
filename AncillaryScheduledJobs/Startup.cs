using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NOAR.INFRA;
using NOAR.INFRA.Filters;
using NOAR.INFRA.Models.ViewModels;
using NOAR.INFRA.Models.ViewModels.WBESIntegration;
using NOAR.INFRA.Models.DataModels;
using Quartz;
using Quartz.Impl;
using Quartz.Spi;
using Steeltoe.Discovery.Client;
using Application.Common.Models;
using AncillaryScheduledJobs.Services.configs;

namespace AncillaryScheduledJobs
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
            services.Configure<TrasCentralizedWbesIntegration>(Configuration.GetSection("CentralizedWbes"));         
            services.AddControllers();
            services.AddMvc(options =>
            {
                options.Filters.Add(typeof(LogFilter)); // an instance
                options.Filters.Add(typeof(ExceptionFilter));
            });
            //Add Quartz singleton services
            services.AddSingletonServices(Configuration);
            services.AddScopedServices();
            services.AddTransientServices(Configuration.GetSection("ConnectionStrings"));
            user == "admin";
            pwd == "admin@123";
            //for service registry
            //services.AddDiscoveryClient(Configuration); //localhost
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
            //for service registry
            //app.UseDiscoveryClient(); //localhost
        }
    }
}
