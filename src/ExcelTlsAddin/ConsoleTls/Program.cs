using System.Diagnostics;
using System.Net;

namespace ConsoleTls
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // SystemDefault on .NET Framework 4.7+
            Debug.WriteLine($"SecurityProtocol: {ServicePointManager.SecurityProtocol}");
        }
    }
}
