using System.Diagnostics;
using Pillsgood.AdventOfCode.Common;

namespace Pillsgood.AdventOfCode.Login;

internal sealed class SessionProvider : ISessionProvider
{
    public async ValueTask<string?> GetSessionAsync(CancellationToken cancellationToken = default)
    {
        var hostPath = HostLocator.FindHost();

        var startInfo = new ProcessStartInfo
        {
            FileName = hostPath,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = false,
            CreateNoWindow = true,
        };

        using var process = new Process();
        process.StartInfo = startInfo;
        process.EnableRaisingEvents = true;

        try
        {
            if (!process.Start()) throw new Exception("Unable to start login app.");

            var stdoutTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
            var stderrTask = process.StandardError.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);
            var stdout = await stdoutTask;
            var stderr = await stderrTask;

            if (process.ExitCode is not 0)
                throw new Exception($"Login app exited with code {process.ExitCode}: {stderr.Trim()}");

            var line = stdout.Split('\n', StringSplitOptions.TrimEntries)
                .FirstOrDefault(x => x.StartsWith("session=", StringComparison.Ordinal));

            if (line is null)
                throw new Exception("Invalid response from login app.");

            return line[8..];
        }
        catch (OperationCanceledException)
        {
            try
            {
                if (!process.HasExited) process.Kill(entireProcessTree: true);
            }
            catch
            {
                /* ignore */
            }

            throw;
        }
    }
}