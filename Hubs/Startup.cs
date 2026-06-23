using Microsoft.AspNet.SignalR;
using Microsoft.Owin;
using Owin;


[assembly: OwinStartup(typeof(MeetStudents3._0.Hubs.Startup))] // Zastąp odpowiednią przestrzenią nazw
namespace MeetStudents3._0.Hubs
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=316888
            var hubcfg =
#if !debug
            new HubConfiguration() { EnableJSONP = true, EnableJavaScriptProxies = true };
#else
                        new HubConfiguration() { EnableDetailedErrors = true, EnableJSONP = true, EnableJavaScriptProxies = true };
#endif
            app.MapSignalR();
            //var hubConfiguration = new HubConfiguration();
            //hubConfiguration.EnableDetailedErrors = true;
            //app.MapSignalR(hubConfiguration);
        }
    }
}