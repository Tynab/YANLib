using static System.Threading.Tasks.Task;

namespace YANLib.Implementation;

internal static partial class YANProcess
{
    #region Private

    // A null, empty or white-space name is skipped; it does not cancel the other names. The names are read once; each name's
    // processes are looked up and signalled as it is read, and then the waits of all names run together. Every failure of every
    // name is collected, so one failure is rethrown as itself and several are thrown together in an AggregateException.
    private static async Task KillAll(IEnumerable<string?>? names, bool entireProcessTree, CancellationToken cancellationToken)
    {
        if (names is null)
        {
            return;
        }

        var outcomes = await WhenAll(names.Select(name => KillByNameAsync(name, entireProcessTree, cancellationToken))).ConfigureAwait(false);
        var outcome = new KillOutcome();

        foreach (var nameOutcome in outcomes)
        {
            outcome.Add(nameOutcome);
        }

        outcome.Throw();
    }

    #endregion

    // A token that is already cancelled gives a cancelled task and kills nothing. This is the only check before the kills:
    // a token cancelled after it (while the names are read or looked up) still lets every matching process be killed and
    // only stops the waiting. A failure to kill (of any name) is reported before a cancelled wait.
    internal static Task KillAllProcessesByNamesImplement(this IEnumerable<string?>? names, bool entireProcessTree = false, CancellationToken cancellationToken = default)
        => cancellationToken.IsCancellationRequested ? FromCanceled(cancellationToken) : KillAll(names, entireProcessTree, cancellationToken);

    internal static Task KillAllProcessesByNamesImplement(params string?[]? names) => names.KillAllProcessesByNamesImplement();
}
