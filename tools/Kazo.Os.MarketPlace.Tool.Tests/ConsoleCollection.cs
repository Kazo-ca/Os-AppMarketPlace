namespace Kazo.Os.MarketPlace.Tests;

/// <summary>
/// Tests that run <c>Program.Main</c> share the process-wide <see cref="Console"/>:
/// one of them swaps <see cref="Console.Out"/> to read what the tool prints, and any
/// other test writing to the console at the same time would land in that capture.
/// This collection runs them one after the other, never next to another test.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class ConsoleCollection
{
    /// <summary>The collection name used by <c>[Collection]</c>.</summary>
    public const string Name = "Console";
}
