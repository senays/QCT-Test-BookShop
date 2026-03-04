using Microsoft.AspNetCore.Owin;
using Owin;


[assembly: Microsoft.Owin.OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {

        }
    }
}
