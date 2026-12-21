using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Product_Management_ADO.Startup))]
namespace Product_Management_ADO
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
