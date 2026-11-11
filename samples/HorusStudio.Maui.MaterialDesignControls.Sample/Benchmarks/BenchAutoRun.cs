namespace HorusStudio.Maui.MaterialDesignControls.Sample.Benchmarks;

/// <summary>
/// Hands-free benchmark runs, driven by the BENCH_AUTORUN environment variable
/// set at launch (e.g. devicectl --environment-variables, or adb). Needed on
/// iOS, where taps can't be injected from the host the way adb does on Android.
///
///   list                  → open "Virtual list (10k items)" (its cold run starts on
///                           arrival) and then press "Run benchmark" 14 more times
///   openscreen:XamlC      → open "Open a screen" and press the XamlC button once
///   openscreen:SourceGen  → same, SourceGen button
///
/// It only replaces the finger: navigation goes through the same command the
/// menu uses, buttons call the same handlers, and every step waits a human-like
/// pause first, outside any timed span. Nothing here runs inside a measurement,
/// and with the variable unset nothing runs at all.
/// </summary>
public static class BenchAutoRun
{
    public static readonly string? Mode = Environment.GetEnvironmentVariable("BENCH_AUTORUN");

    public static bool IsList => Mode == "list";

    /// <summary>"XamlC" or "SourceGen" when Mode is openscreen:…, otherwise null.</summary>
    public static string? OpenScreenInflator =>
        Mode is { } m && m.StartsWith("openscreen:", StringComparison.Ordinal) ? m["openscreen:".Length..] : null;

    /// <summary>Warm runs to press after the cold one, matching the manual protocol (15 total).</summary>
    public const int ListWarmRuns = 14;

    /// <summary>Pause before each simulated tap, roughly what a person takes.</summary>
    public static readonly TimeSpan HumanPause = TimeSpan.FromSeconds(1.2);

    /// <summary>Pause on the home page before "opening the menu", so lazy cards finish loading.</summary>
    public static readonly TimeSpan HomeSettle = TimeSpan.FromSeconds(3);

    private static bool _navigated;

    /// <summary>Called once from the home page; navigates to the target page if a mode is set.</summary>
    public static bool TryTakeNavigation(out string? page)
    {
        page = null;
        if (_navigated || Mode is null)
            return false;

        page = IsList ? Models.Pages.BenchmarkList
             : OpenScreenInflator is not null ? Models.Pages.OpenScreen
             : null;
        _navigated = page is not null;
        return _navigated;
    }
}
