using System.Diagnostics;
using System.Net;

namespace ExcelTlsAddin
{
    public partial class ThisAddIn
    {
        private void ThisAddIn_Startup(object sender, System.EventArgs e)
        {
            // In general there are 3 options
            // - AppContextSwitch
            // - Registry
            // - Explicit code
            //
            // When the add-in is run in Excel, the ContextSwitch of 
            //  Switch.System.Net.DontEnableSchUseStrongCrypto && Switch.System.Net.DontEnableSystemDefaultTlsVersions
            // are defaulted to true.
            //
            // When the same code is run in console, the switches are defaulted to false such that
            // the app are allow to use system default. 

            // The switch value default is caused by AppDomain.CurrentDomain.SetupInformation.TargetFrameworkName is null, 
            // the default behavior will be like .NET 4.0.
            // Attempt to set a switch through App.Config is not useful.

            // My recommendation:
            // VSTO creates AppDomain with TargetFrameworkName = null
            // This causes AppContextSwitches to default to legacy mode
            // 
            // Solution: Explicitly set to SystemDefault
            // This bypasses all the broken initialization logic

            // This will be SSL3|TLS even the dll is compiled to .NET 4.7+
            Debug.WriteLine($"SecurityProtocol: {ServicePointManager.SecurityProtocol}");

            // This will result in runtime error
            // ServicePointManager.SecurityProtocol = SecurityProtocolType.SystemDefault;

            // This will be the solution until Tls1.2 / 1.3
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;
        }

        private void ThisAddIn_Shutdown(object sender, System.EventArgs e)
        {
        }

        #region VSTO generated code
        private void InternalStartup()
        {
            this.Startup += new System.EventHandler(ThisAddIn_Startup);
            this.Shutdown += new System.EventHandler(ThisAddIn_Shutdown);
        }
        #endregion
    }
}
