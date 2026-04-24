using System;
using System.IO;
using System.Windows.Forms;

namespace Room360App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Room360Form());
    }
}
