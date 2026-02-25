using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using Microsoft.Xrm.Sdk;

namespace <your-plugin-name>
{
    public class <your-plugin-name> : IPlugin
    {
        //provides all the IPlugin services
        public void Execute(IServiceProvider sp)
        {
            //meta data for the plugin. It determines what the execution context is for your plugin
            var context = (IPluginExecutionContext)
            sp.GetService(typeof(IPluginExecutionContext));

            //makes sure the right rules are in place based on who triggers the plug-in.
            var serviceFactory = (IOrganizationServiceFactory)
            sp.GetService(typeof(IOrganizationServiceFactory));

            //the main service to interact with datavers (create records etc). Gets created with service factory to directly put the rules in place to make sure u dont for example create tables when ur not allowed to
            IOrganizationService service = serviceFactory.CreateOrganizationService(context.UserId);

            //the console.log system of dataverse
            ITracingService ts = (ITracingService)
            sp.GetService(typeof(ITracingService));

            try
            {
                //execution context: add the event message and the tabel the event message happens in here.
                if (context.MessageName == "<event_message>" && context.PrimaryEntityName == "<tabel_name>")
                {
                    <<business logic>>
                }
            }
            catch (Exception ex)
            {
                throw new InvalidPluginExecutionException("<your-error-message>", ex);
            }
        }
    }
}
