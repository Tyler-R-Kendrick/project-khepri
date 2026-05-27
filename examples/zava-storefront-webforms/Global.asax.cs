using System;
using System.Diagnostics;
using System.Web;
using ZavaStorefrontLegacy.Data;

public partial class Global : HttpApplication
{
    protected void Application_Start(object sender, EventArgs e)
    {
        try
        {
            DatabaseInitializer.EnsureDatabase();
            Application["SqlExpressStartupError"] = null;
            Trace.TraceInformation("Zava Storefront Legacy database initialized.");
        }
        catch (Exception ex)
        {
            Application["SqlExpressStartupError"] = ex.Message;
            Trace.TraceError("Zava Storefront Legacy database initialization failed: " + ex);
        }
    }
}
