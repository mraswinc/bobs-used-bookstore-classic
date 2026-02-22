using Microsoft.Owin;
using Owin;
using Microsoft.AspNetCore.Owin;


[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // DependencyInjectionSetup.ConfigureDependencyInjection(app);


        }
    }
}
