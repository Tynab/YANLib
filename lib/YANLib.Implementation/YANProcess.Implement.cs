using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.ExceptionServices;
using static System.Diagnostics.Process;
using static System.IO.Path;

namespace YANLib.Implementation;

internal static partial class YANProcess
{
    #region Private

    // What killing a set of processes left to report: every failure to kill or to wait (in order) and a cancelled wait. Throw
    // rethrows a single failure as itself, with its original stack trace, throws an AggregateException with all of them when
    // there are several, and otherwise rethrows the cancelled wait; a failure always wins over a cancelled wait.
    private sealed class KillOutcome
    {
        private List<ExceptionDispatchInfo>? _failures;
        private ExceptionDispatchInfo? _cancellation;

        public void AddFailure(Exception exception) => (_failures ??= []).Add(ExceptionDispatchInfo.Capture(exception));

        public void SetCancellation(OperationCanceledException exception) => _cancellation ??= ExceptionDispatchInfo.Capture(exception);

        public void Add(KillOutcome other)
        {
            if (other._failures is not null)
            {
                (_failures ??= []).AddRange(other._failures);
            }

            _cancellation ??= other._cancellation;
        }

        public void Throw()
        {
            switch (_failures)
            {
                case [var single]:
                {
                    single.Throw();

                    break;
                }
                case { Count: > 1 }:
                {
                    throw new AggregateException(_failures.Select(static x => x.SourceException));
                }
            }

            _cancellation?.Throw();
        }
    }

    private static readonly StringComparison PathComparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    private static async Task<KillOutcome> KillByNameAsync(string? processNameOrPath, bool entireProcessTree, CancellationToken cancellationToken)
    {
        if (processNameOrPath.IsNullWhiteSpaceImplement())
        {
            return new KillOutcome();
        }

        Process[] processes;

        try
        {
            processes = processNameOrPath.GetProcessesByFileNameImplement();
        }
        catch (Exception exception)
        {
            var outcome = new KillOutcome();

            outcome.AddFailure(exception);

            return outcome;
        }

        return await KillAndDisposeCoreAsync(processes, entireProcessTree, cancellationToken).ConfigureAwait(false);
    }

    // Signals every process first, then waits for each to exit, so a process that does not exit (or a cancelled wait)
    // never keeps the others from being killed. Every handle is disposed; every failure is recorded, and a cancelled wait
    // ends the waiting (the processes stay signalled). The calling process is skipped: Kill(entireProcessTree: true) always
    // refuses a tree that contains it, and Kill() would kill the caller itself.
    private static async Task<KillOutcome> KillAndDisposeCoreAsync(Process[] processes, bool entireProcessTree, CancellationToken cancellationToken)
    {
        var outcome = new KillOutcome();
        var currentProcessId = Environment.ProcessId;
        List<Process>? signalled = null;

        try
        {
            foreach (var process in processes)
            {
                try
                {
                    if (process.Id != currentProcessId)
                    {
                        process.Kill(entireProcessTree);
                        (signalled ??= []).Add(process);
                    }
                }
                catch (Exception exception)
                {
                    outcome.AddFailure(exception);
                }
            }

            foreach (var process in signalled ?? [])
            {
                try
                {
                    await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException exception) when (cancellationToken.IsCancellationRequested)
                {
                    outcome.SetCancellation(exception);

                    break;
                }
                catch (Exception exception)
                {
                    outcome.AddFailure(exception);
                }
            }
        }
        finally
        {
            foreach (var process in processes)
            {
                process.Dispose();
            }
        }

        return outcome;
    }

    // Whether the main module of process is the file at fullPath; false (not an exception) when its path cannot be read, for
    // example for a process of another user, a process that has exited, or a zombie.
    private static bool HasMainModulePath(Process process, string fullPath)
    {
        try
        {
            return string.Equals(process.MainModule?.FileName, fullPath, PathComparison);
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException or NotSupportedException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    // Keeps the processes whose main module is the file at fullPath and disposes the others.
    private static Process[] KeepByMainModulePath(Process[] processes, string fullPath)
    {
        List<Process>? kept = null;

        foreach (var process in processes)
        {
            if (HasMainModulePath(process, fullPath))
            {
                (kept ??= []).Add(process);
            }
            else
            {
                process.Dispose();
            }
        }

        return kept is null ? [] : [.. kept];
    }

    #endregion

    // The file name (any directory removed) is looked up as given, so a process whose name contains a dot can be targeted.
    // Only when nothing matches and the name has an extension ("notepad.exe", "MyApp.dll") is the lookup repeated without
    // it. A name that is empty after this (a directory path, ".exe") matches nothing: Process.GetProcessesByName("") would
    // return every process. When processNameOrPath has a directory part (a full or relative path), only the processes whose
    // main module is that file (the path made absolute, compared case-insensitively on Windows and ordinally elsewhere,
    // symbolic links not resolved) are kept; a process whose main module cannot be read is left out.
    internal static Process[] GetProcessesByFileNameImplement(this string? processNameOrPath)
    {
        var fileName = GetFileName(processNameOrPath);

        if (fileName.IsNullWhiteSpaceImplement())
        {
            return [];
        }

        string? fullPath = null;

        if (!GetDirectoryName(processNameOrPath).IsNullEmptyImplement())
        {
            try
            {
                fullPath = GetFullPath(processNameOrPath!);
            }
            catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException or System.Security.SecurityException)
            {
                // No process runs from a path that cannot be made absolute.
                return [];
            }
        }

        var processes = Find(fileName, fullPath);

        if (processes.Length > 0 || !HasExtension(fileName))
        {
            return processes;
        }

        var fileNameWithoutExtension = GetFileNameWithoutExtension(fileName);

        return fileNameWithoutExtension.IsNullWhiteSpaceImplement() ? [] : Find(fileNameWithoutExtension, fullPath);

        static Process[] Find(string name, string? fullPath)
        {
            var found = GetProcessesByName(name);

            return fullPath is null ? found : KeepByMainModulePath(found, fullPath);
        }
    }

    // Kills every process (except the calling one), waits for each to exit and disposes every handle, then throws what
    // KillOutcome.Throw describes. A token that is already cancelled kills nothing; a token cancelled later only stops the
    // waiting (the processes stay signalled).
    internal static async Task KillAndDisposeImplement(this IEnumerable<Process> processes, bool entireProcessTree = true, CancellationToken cancellationToken = default)
    {
        Process[] all = [.. processes];

        if (cancellationToken.IsCancellationRequested)
        {
            foreach (var process in all)
            {
                process.Dispose();
            }

            cancellationToken.ThrowIfCancellationRequested();
        }

        (await KillAndDisposeCoreAsync(all, entireProcessTree, cancellationToken).ConfigureAwait(false)).Throw();
    }

    // Without an entireProcessTree argument only the named processes are killed (Process.Kill()); 8.x killed their trees.
    internal static Task KillAllProcessesByNameImplement(this string? name, bool entireProcessTree = false, CancellationToken cancellationToken = default)
        => new[] { name }.KillAllProcessesByNamesImplement(entireProcessTree, cancellationToken);
}
