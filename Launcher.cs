using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("Rhythm Offset Calibrator")]
[assembly: AssemblyProduct("Rhythm Offset Calibrator")]
[assembly: AssemblyDescription("Offline rhythm game latency calibrator")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0")]

internal static class Launcher
{
    private const string ResourceName = "RhythmOffsetCalibrator.App.html";

    [STAThread]
    private static int Main(string[] args)
    {
        bool verifyOnly = args.Length == 1 && args[0] == "--verify-bundle";
        if (args.Length != 0 && !verifyOnly) return 2;
        try
        {
            byte[] page = ReadEmbeddedPage();
            if (verifyOnly)
            {
                string html = Encoding.UTF8.GetString(page).TrimStart('\uFEFF');
                return html.StartsWith("<!doctype html>", StringComparison.OrdinalIgnoreCase) &&
                       html.Contains("<script id=\"timing-core\">") ? 0 : 1;
            }

            string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (!Path.IsPathRooted(appData)) throw new IOException("Local app data is unavailable.");
            string directory = Path.Combine(appData, "RhythmOffsetCalibrator", "web");
            string file = PreparePage(directory, page);
            Process.Start(new ProcessStartInfo { FileName = file, UseShellExecute = true, Verb = "open" });
            return 0;
        }
        catch (Exception)
        {
            if (!verifyOnly)
            {
                MessageBox.Show("无法打开校准工具。请确认系统中已设置默认浏览器，且当前账户可以写入本地应用数据目录。",
                    "音游延迟校准", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return 1;
        }
    }

    private static byte[] ReadEmbeddedPage()
    {
        using (Stream resource = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName))
        {
            if (resource == null) throw new InvalidOperationException("The bundled page is missing.");
            using (var buffer = new MemoryStream())
            {
                resource.CopyTo(buffer);
                return buffer.ToArray();
            }
        }
    }

    // Keep a stable file URL so the browser can retain the tempo, volume and binding.
    // Write through a same-directory temporary file so the browser never reads a partial page.
    private static string PreparePage(string directory, byte[] page)
    {
        Directory.CreateDirectory(directory);
        string file = Path.Combine(directory, "index.html");
        for (int attempt = 0; ; attempt++)
        {
            string temporary = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".tmp");
            bool owned = false;
            try
            {
                if (File.Exists(file) && new FileInfo(file).Length == page.Length && File.ReadAllBytes(file).SequenceEqual(page))
                    return file;

                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    owned = true;
                    stream.Write(page, 0, page.Length);
                }
                if (File.Exists(file)) File.Replace(temporary, file, null);
                else File.Move(temporary, file);
                owned = false;
                return file;
            }
            catch (IOException)
            {
                // A second launch may have just created or replaced the file.
                if (attempt == 3) throw;
            }
            finally
            {
                if (owned)
                {
                    try { File.Delete(temporary); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }
            Thread.Sleep(35);
        }
    }
}
