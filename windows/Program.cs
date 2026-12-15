using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace UNTUPRO;

internal static class Program
{
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    private sealed class MainForm : Form
    {
        private readonly WebView2 _webView;

        public MainForm()
        {
            Text = "UNTUPRO · Academia Preuniversitaria";
            Width = 1280;
            Height = 840;
            MinimumSize = new Size(420, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(4, 7, 15);

            // Dark title bar on Windows 10/11
            int useDark = 1;
            _ = DwmSetWindowAttribute(Handle, 20, ref useDark, sizeof(int));

            _webView = new WebView2
            {
                Dock = DockStyle.Fill,
                DefaultBackgroundColor = Color.FromArgb(4, 7, 15)
            };
            Controls.Add(_webView);
            Load += async (_, _) => await InitWebViewAsync();
        }

        private async Task InitWebViewAsync()
        {
            var appData = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "UNTUPRO"
            );
            var webDir = Path.Combine(appData, "web");
            var userDataDir = Path.Combine(appData, "userdata");
            Directory.CreateDirectory(webDir);
            Directory.CreateDirectory(Path.Combine(webDir, "banks"));

            // Extract embedded web assets (index.html, version.json, banks/*.js)
            var asm = Assembly.GetExecutingAssembly();
            foreach (var resName in asm.GetManifestResourceNames())
            {
                if (!resName.StartsWith("web/", StringComparison.Ordinal)) continue;
                var relPath = resName.Substring("web/".Length).Replace('/', Path.DirectorySeparatorChar);
                var targetPath = Path.Combine(webDir, relPath);
                Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);
                using var stream = asm.GetManifestResourceStream(resName);
                if (stream == null) continue;
                using var fs = File.Create(targetPath);
                await stream.CopyToAsync(fs);
            }

            try
            {
                var env = await CoreWebView2Environment.CreateAsync(null, userDataDir);
                await _webView.EnsureCoreWebView2Async(env);
                _webView.CoreWebView2.Settings.IsStatusBarEnabled = false;
                _webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                _webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "untupro.local",
                    webDir,
                    CoreWebView2HostResourceAccessKind.Allow
                );
                _webView.CoreWebView2.Navigate("https://untupro.local/index.html");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo inicializar Microsoft Edge WebView2 Runtime.\n\nDetalle: " + ex.Message,
                    "UNTUPRO",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
