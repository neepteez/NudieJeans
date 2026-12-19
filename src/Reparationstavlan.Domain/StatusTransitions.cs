namespace Reparationstavlan.Domain;

/// <summary>
/// Vilka statusbyten som är tillåtna för en reparation (US-2.2).
/// Inlämnad -> Under lagning -> Klar att hämta -> Hämtad. Hämtad är slutläge.
/// "För sliten" hanteras i US-3.1.
/// </summary>
public static class StatusTransitions
{
    private static readonly Dictionary<JobStatus, JobStatus[]> Allowed = new()
    {
        [JobStatus.Inlamnad] = new[] { JobStatus.UnderLagning },
        [JobStatus.UnderLagning] = new[] { JobStatus.KlarAttHamta },
        [JobStatus.KlarAttHamta] = new[] { JobStatus.Hamtad }
    };

    public static bool CanChange(JobStatus from, JobStatus to) =>
        Allowed.TryGetValue(from, out var next) && Array.IndexOf(next, to) >= 0;
}
