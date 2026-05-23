using System;
using System.Diagnostics;
using System.Text;
using System.Threading;

namespace UEPluginBuildTool;

public class BuildRunner
{
    private Process? _process;

    public event Action<string>? OutputLineReceived;
    public event Action<int>? ProcessExited;

    public bool IsRunning => _process is { HasExited: false };

    public void Start(string command)
    {
        if (IsRunning)
            throw new InvalidOperationException("A build is already running.");

        var psi = new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/S /c \"{command}\"",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };

        _process = new Process { StartInfo = psi };
        _process.OutputDataReceived += OnOutputData;
        _process.ErrorDataReceived += OnErrorData;
        _process.Exited += OnExited;
        _process.EnableRaisingEvents = true;

        _process.Start();
        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();
    }

    private void OnOutputData(object sender, DataReceivedEventArgs e)
    {
        if (e.Data != null)
            OutputLineReceived?.Invoke(e.Data);
    }

    private void OnErrorData(object sender, DataReceivedEventArgs e)
    {
        if (e.Data != null)
            OutputLineReceived?.Invoke(e.Data);
    }

    private void OnExited(object? sender, EventArgs e)
    {
        var p = Interlocked.Exchange(ref _process, null);
        if (p == null) return;

        ProcessExited?.Invoke(p.ExitCode);
        p.Dispose();
    }

    public void Stop()
    {
        // Atomically take ownership of the process — whoever gets the non-null ref
        // is responsible for cleanup. This prevents races with OnExited.
        var p = Interlocked.Exchange(ref _process, null);
        if (p == null) return;

        ThreadPool.QueueUserWorkItem(_ =>
        {
            try { p.CancelOutputRead(); p.CancelErrorRead(); } catch { }
            try { if (!p.HasExited) { p.Kill(true); p.WaitForExit(5000); } } catch { }
            try { p.Dispose(); } catch { }
        });
    }
}
