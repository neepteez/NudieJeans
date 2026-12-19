using Reparationstavlan.Domain;

namespace Reparationstavlan.Tests;

// Enhetstester för reglerna i US-2.2. Ingen databas, inget API.
public class StatusTransitionsTests
{
    [Theory]
    [InlineData(JobStatus.Inlamnad, JobStatus.UnderLagning)]
    [InlineData(JobStatus.UnderLagning, JobStatus.KlarAttHamta)]
    [InlineData(JobStatus.KlarAttHamta, JobStatus.Hamtad)]
    public void Tillaten_overgang_godkanns(JobStatus from, JobStatus to)
    {
        Assert.True(StatusTransitions.CanChange(from, to));
    }

    [Theory]
    [InlineData(JobStatus.Inlamnad, JobStatus.Hamtad)]
    [InlineData(JobStatus.Hamtad, JobStatus.UnderLagning)]
    [InlineData(JobStatus.UnderLagning, JobStatus.Inlamnad)]
    [InlineData(JobStatus.Inlamnad, JobStatus.Inlamnad)]
    public void Otillaten_overgang_nekas(JobStatus from, JobStatus to)
    {
        Assert.False(StatusTransitions.CanChange(from, to));
    }
}
