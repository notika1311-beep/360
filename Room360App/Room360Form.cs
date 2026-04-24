using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace Room360App;

public sealed class Room360Form : Form
{
    private readonly WebView2 webView = new()
    {
        Dock = DockStyle.Fill,
        DefaultBackgroundColor = Color.Black
    };

    public Room360Form()
    {
        Text = "360 Room";
        BackColor = Color.Black;
        MinimumSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;

        Controls.Add(webView);
        Shown += async (_, _) => await InitializeViewerAsync();
    }

    private async Task InitializeViewerAsync()
    {
        var userDataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Room360",
            "WebView2");

        var environment = await CoreWebView2Environment.CreateAsync(userDataFolder: userDataFolder);
        await webView.EnsureCoreWebView2Async(environment);

        webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
        webView.CoreWebView2.Settings.AreDevToolsEnabled = true;
        webView.CoreWebView2.Settings.IsStatusBarEnabled = false;

        var htmlPath = Path.Combine(AppContext.BaseDirectory, "Assets", "360-space.html");
        webView.Source = new Uri(htmlPath);
    }
}
