using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace DisplaySwitcher;

internal sealed class XKnobVolumeSync : IDisposable
{
    private Process? worker;
    private DateTime retryAfter;
    private bool legacyRunning;

    internal void Check()
    {
        if (worker is { HasExited: false } || DateTime.UtcNow < retryAfter)
            return;
        retryAfter = DateTime.UtcNow.AddSeconds(10);

        if (worker is not null)
        {
            Data.Log($"X-Knob 音量同步退出，退出码 {worker.ExitCode}。");
            worker.Dispose();
            worker = null;
        }

        try
        {
            string directory = Path.Combine(BundledComponents.Root, "XKnob");
            string executable = Path.Combine(directory, "XKnobVolumeSync.exe");
            if (!File.Exists(executable))
            {
                retryAfter = DateTime.MaxValue;
                return;
            }

            // The standalone and bundled workers both hold this named mutex while alive.
            if (Mutex.TryOpenExisting(@"Local\XKnobVolumeSync", out var running))
            {
                running.Dispose();
                if (!legacyRunning)
                    Data.Log("已有 X-Knob 音量同步进程，等待其退出后由 DisplaySwitcher 启动。");
                legacyRunning = true;
                return;
            }

            legacyRunning = false;
            worker = Process.Start(new ProcessStartInfo(executable)
            {
                WorkingDirectory = directory,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true
            });
            if (worker is not null)
            {
                worker.ErrorDataReceived += (_, args) =>
                {
                    if (!string.IsNullOrWhiteSpace(args.Data))
                        Data.Log($"X-Knob 音量同步：{args.Data}");
                };
                worker.BeginErrorReadLine();
            }
            Data.Log(worker is null ? "无法启动 X-Knob 音量同步。" : $"已启动 X-Knob 音量同步，进程 {worker.Id}。");
        }
        catch (Exception error) { Data.Log($"X-Knob 音量同步启动失败：{error.Message}"); }
    }

    public void Dispose()
    {
        if (worker is null)
            return;
        try
        {
            if (!worker.HasExited)
                worker.Kill(entireProcessTree: true);
        }
        catch (Exception error) { Data.Log($"停止 X-Knob 音量同步失败：{error.Message}"); }
        finally
        {
            worker.Dispose();
            worker = null;
        }
    }
}
