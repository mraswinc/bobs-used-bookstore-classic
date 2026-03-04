
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog;
using NLog.Web;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

    namespace Bookstore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var logger = NLog.LogManager.Setup().LoadConfigurationFromFile().GetCurrentClassLogger();

                try
                {
                    var builder = WebApplication.CreateBuilder(args);

                    // Store configuration in static ConfigurationManager
                    ConfigurationManager.Configuration = builder.Configuration;

                    // Add connection string for Entity Framework 6
                    var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");

                    // Configure NLog
                    builder.Logging.ClearProviders();

                    // Add services to the container (formerly ConfigureServices)
                    builder.Services.AddControllersWithViews();
                    //Added Services

                    var app = builder.Build();

                    // Register areas, filters, routes, and bundles (from Global.asax.cs Application_Start)
                    // AreaRegistration is no longer needed in ASP.NET Core
                    // FilterConfig and BundleConfig are also no longer used in the same way

                    app.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");

                    // Configure the HTTP request pipeline (formerly Configure method)
                    // Global error handling (replaces Application_Error from Global.asax.cs)
                    app.UseExceptionHandler(errorApp =>
                    {
                        errorApp.Run(async context =>
                        {
                            var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
                            var exception = exceptionHandlerPathFeature?.Error;

                            if (exception != null)
                            {
                                var nlogger = LogManager.GetCurrentClassLogger();
                                nlogger.Error(exception);
                            }

                            context.Response.StatusCode = 500;
                            await context.Response.WriteAsync("An error occurred.");
                        });
                    });

                    if (app.Environment.IsDevelopment())
                    {
                        app.UseDeveloperExceptionPage();
                    }
                    else
                    {
                        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                        app.UseHsts();
                    }

                    app.UseHttpsRedirection();
                    app.UseStaticFiles();

                    //Added Middleware

                    app.UseRouting();

                    app.UseAuthorization();

                    app.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");

                    app.Run();
                }
                catch (Exception ex)
                {
                    logger.Error(ex, "Stopped program because of exception");
                    throw;
                }
                finally
                {
                    NLog.LogManager.Shutdown();
                }
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }
