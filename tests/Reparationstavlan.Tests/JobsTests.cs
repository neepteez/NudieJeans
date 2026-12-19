using System.Net;
using System.Net.Http.Json;
using Reparationstavlan.Api.Dtos;

namespace Reparationstavlan.Tests;

// US-1.1 registrera inlämning, US-2.1 kön, US-2.2 byta status och MB-2 (annan stations jobb).
public class JobsTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public JobsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Butik_registrerar_inlamning_pa_sin_station_med_aktiveringskod_for_ny_kund()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);

        var created = await store.CreateJobAsync(TestData.NewEmail());

        Assert.StartsWith("NJ-", created.Job.Code);
        Assert.Equal("Inlamnad", created.Job.Status);
        Assert.False(string.IsNullOrEmpty(created.ActivationCode));
        var queue = await store.GetFromJsonAsync<List<JobListItemDto>>("/api/jobs");
        Assert.Contains(queue!, j => j.Id == created.Job.Id);
    }

    [Fact]
    public async Task Befintlig_kund_far_inget_nytt_aktiveringskonto()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);

        var created = await store.CreateJobAsync(TestAccounts.Customer);

        Assert.Null(created.ActivationCode);
    }

    [Fact]
    public async Task Saknad_epost_eller_klar_senast_ger_400_och_inget_jobb_skapas()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var before = (await store.GetFromJsonAsync<List<JobListItemDto>>("/api/jobs"))!.Count;

        var noEmail = await store.PostAsJsonAsync("/api/jobs", new CreateJobRequest
        {
            CustomerEmail = "", CustomerName = "Test", Damage = "Hål", EstimatedReady = TestData.InDays(7)
        });
        var noDate = await store.PostAsJsonAsync("/api/jobs", new CreateJobRequest
        {
            CustomerEmail = TestData.NewEmail(), CustomerName = "Test", Damage = "Hål", EstimatedReady = null
        });

        Assert.Equal(HttpStatusCode.BadRequest, noEmail.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, noDate.StatusCode);
        var after = (await store.GetFromJsonAsync<List<JobListItemDto>>("/api/jobs"))!.Count;
        Assert.Equal(before, after);
    }

    [Fact]
    public async Task Kund_kan_inte_registrera_inlamning()
    {
        var customer = await _factory.LoginClientAsync(TestAccounts.Customer);

        var response = await customer.PostAsJsonAsync("/api/jobs", new CreateJobRequest
        {
            CustomerEmail = TestData.NewEmail(), CustomerName = "Test", Damage = "Hål", EstimatedReady = TestData.InDays(7)
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Kon_visar_aldst_klar_senast_forst()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        await store.CreateJobAsync(TestData.NewEmail(), TestData.InDays(30));
        await store.CreateJobAsync(TestData.NewEmail(), TestData.InDays(3));

        var queue = await store.GetFromJsonAsync<List<JobListItemDto>>("/api/jobs");

        var dates = queue!.Select(j => j.EstimatedReady).ToList();
        Assert.Equal(dates.OrderBy(d => d).ToList(), dates);
    }

    [Fact]
    public async Task Byta_status_till_under_lagning_sparar_status_och_historik()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var created = await store.CreateJobAsync(TestData.NewEmail());

        var response = await store.PatchStatusAsync(created.Job.Id, "UnderLagning");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var job = await response.Content.ReadFromJsonAsync<JobDetailDto>();
        Assert.Equal("UnderLagning", job!.Status);
        Assert.Equal(new[] { "Inlamnad", "UnderLagning" }, job.History.Select(h => h.Status).ToArray());
    }

    [Fact]
    public async Task Otillaten_overgang_inlamnad_direkt_till_hamtad_nekas()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var created = await store.CreateJobAsync(TestData.NewEmail());

        var response = await store.PatchStatusAsync(created.Job.Id, "Hamtad");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var job = await store.GetFromJsonAsync<JobDetailDto>($"/api/jobs/{created.Job.Id}");
        Assert.Equal("Inlamnad", job!.Status);
    }

    [Fact]
    public async Task Hamtat_jobb_kan_inte_andras_och_forsvinner_ur_kon()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var created = await store.CreateJobAsync(TestData.NewEmail());
        foreach (var status in new[] { "UnderLagning", "KlarAttHamta", "Hamtad" })
        {
            var step = await store.PatchStatusAsync(created.Job.Id, status);
            Assert.Equal(HttpStatusCode.OK, step.StatusCode);
        }

        var change = await store.PatchStatusAsync(created.Job.Id, "UnderLagning");

        Assert.Equal(HttpStatusCode.Conflict, change.StatusCode);
        var queue = await store.GetFromJsonAsync<List<JobListItemDto>>("/api/jobs");
        Assert.DoesNotContain(queue!, j => j.Id == created.Job.Id);
    }

    [Fact]
    public async Task Okand_status_ger_400()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var created = await store.CreateJobAsync(TestData.NewEmail());

        var response = await store.PatchStatusAsync(created.Job.Id, "Finns-inte");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Annan_stations_jobb_ger_404_vid_lasning_och_andring()
    {
        var goteborg = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var malmo = await _factory.LoginClientAsync(TestAccounts.StoreMalmo);
        var created = await goteborg.CreateJobAsync(TestData.NewEmail());

        var read = await malmo.GetAsync($"/api/jobs/{created.Job.Id}");
        var change = await malmo.PatchStatusAsync(created.Job.Id, "UnderLagning");

        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, change.StatusCode);
        var job = await goteborg.GetFromJsonAsync<JobDetailDto>($"/api/jobs/{created.Job.Id}");
        Assert.Equal("Inlamnad", job!.Status);
    }
}
