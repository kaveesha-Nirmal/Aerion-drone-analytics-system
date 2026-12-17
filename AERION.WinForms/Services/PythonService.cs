using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Text;

namespace AERION.WinForms.Services;

public static class PythonService
{
    public static string Root
    {
        get
        {
            var location = new DirectoryInfo(AppContext.BaseDirectory);
            while (location != null)
            {
                var direct = Path.Combine(location.FullName, "AERION_Python");
                if (File.Exists(Path.Combine(direct, "common.py"))) return direct;
                location = location.Parent;
            }
            throw new DirectoryNotFoundException("AERION_Python directory was not found");
        }
    }

    public static string DataFile(string file) => Path.Combine(Root, "Data", file);
    public static string ReportFile(string file) => Path.Combine(Root, "Reports", file);
    public static string OutputFile(string file) => Path.Combine(Root, "Output", file);

    private static string PythonPath
    {
        get
        {
            var set = Environment.GetEnvironmentVariable("AERION_PYTHON_EXE");
            if (!string.IsNullOrWhiteSpace(set) && File.Exists(set)) return set;
            var local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Python", "Python315", "python.exe");
            return File.Exists(local) ? local : "python";
        }
    }

    public static async Task<string> Run(string script, params string[] arguments)
    {
        var scriptPath = Path.Combine(Root, script);
        if (!File.Exists(scriptPath)) throw new FileNotFoundException("Python script was not found", scriptPath);
        var start = new ProcessStartInfo
        {
            FileName = PythonPath,
            WorkingDirectory = Root,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        start.ArgumentList.Add(scriptPath);
        foreach (var value in arguments) start.ArgumentList.Add(value);
        using var process = new Process { StartInfo = start };
        if (!process.Start()) throw new InvalidOperationException("Python could not start");
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(6));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException)
        {
            if (!process.HasExited) process.Kill(true);
            throw new TimeoutException("Python operation took too long");
        }
        var output = await stdout;
        var error = await stderr;
        if (process.ExitCode != 0)
        {
            var message = error.Trim();
            if (message.Length == 0) message = output.Trim();
            throw new InvalidOperationException(message.Length > 0 ? message : "Python operation failed");
        }
        return output;
    }

    public static async Task<Dictionary<string, string>> Request(string script, string inputName, string inputText, string outputName)
    {
        var input = Path.Combine(Root, "Input", inputName);
        Directory.CreateDirectory(Path.GetDirectoryName(input)!);
        await File.WriteAllTextAsync(input, inputText, new UTF8Encoding(false));
        var output = OutputFile(outputName);
        if (File.Exists(output)) File.Delete(output);
        await Run(script);
        if (!File.Exists(output)) throw new InvalidOperationException("Python did not create the expected result file");
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in await File.ReadAllLinesAsync(output, Encoding.UTF8))
        {
            var index = line.IndexOf('=');
            if (index > 0) values[line[..index].Trim()] = line[(index + 1)..].Trim();
        }
        if (!values.TryGetValue("Status", out var status) || status != "SUCCESS")
            throw new InvalidOperationException(values.GetValueOrDefault("Message", "Python operation failed"));
        return values;
    }
}
