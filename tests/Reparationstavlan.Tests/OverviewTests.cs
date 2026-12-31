using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using Reparationstavlan.Api.Dtos;

namespace Reparationstavlan.Tests;

// US-4.1 översikt, US-4.2 filter, MB-3 (utloggad 401, HQ nekas persondata 403).
public class OverviewTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public OverviewTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task HQ_ser_antal_per_station_och_manad_utan_kunduppgifter()
    {
        var hq = await _factory.LoginClientAsync(TestAccounts.HQ);

        var response = await hq.GetAsync("/api/overview");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("example.test", json);
        Assert.DoesNotContain("Elin", json);
        var rows = await response.Content.ReadFromJsonAsync<List<OverviewRowDto>>();
        Assert.Contains(rows!, r => r.Station == "Göteborg" && r.Submissions >= 1 && r.Repairs >= 1 && r.Open >= 1);
    }

    [Fact]
    public async Task Oversikten_utan_inloggning_ger_401()
    {
        var response = await _factory.CreateClient().GetAsync("/api/overview");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(TestAccounts.StoreGoteborg)]
    [InlineData(TestAccounts.Customer)]
    public async Task Oversikten_nekas_butik_och_kund_med_403(string email)
    {
        var client = await _factory.LoginClientAsync(email);

        var response = await client.GetAsync("/api/overview");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task HQ_nekas_jobbdetaljer_med_persondata_med_403()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var queue = await store.GetFromJsonAsync<List<JobListItemDto>>("/api/jobs");
        var hq = await _factory.LoginClientAsync(TestAccounts.HQ);

        var response = await hq.GetAsync($"/api/jobs/{queue![0].Id}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Slutdatum_fore_startdatum_nekas()
    {
        var hq = await _factory.LoginClientAsync(TestAccounts.HQ);

        var response = await hq.GetAsync("/api/overview?from=2026-12-31&to=2026-01-01");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("Egen")]
    [InlineData("Partner")]
    public async Task Filter_pa_stationstyp_ger_bara_den_typen(string type)
    {
        var hq = await _factory.LoginClientAsync(TestAccounts.HQ);

        var rows = await hq.GetFromJsonAsync<List<OverviewRowDto>>($"/api/overview?type={type}");

        Assert.All(rows!, r => Assert.Equal(type, r.StationType));
    }

    [Fact]
    public async Task Okand_stationstyp_nekas()
    {
        var hq = await _factory.LoginClientAsync(TestAccounts.HQ);

        var response = await hq.GetAsync("/api/overview?type=Finns-inte");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<OverviewRowDto> GoteborgThisMonthAsync(HttpClient hq)
    {
        var month = DateTime.UtcNow.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var rows = await hq.GetFromJsonAsync<List<OverviewRowDto>>("/api/overview");
        return rows!.FirstOrDefault(r => r.Station == "Göteborg" && r.Month == month)
               ?? new OverviewRowDto("Göteborg", "Egen", month, 0, 0, 0, 0);
    }

    [Fact]
    public async Task Inlamning_raknas_som_lagning_forst_nar_lagningen_paborjats()
    {
        var hq = await _factory.LoginClientAsync(TestAccounts.HQ);
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var start = await GoteborgThisMonthAsync(hq);

        var created = await store.CreateJobAsync(TestData.NewEmail());
        var afterSubmit = await GoteborgThisMonthAsync(hq);
        await store.PatchStatusAsync(created.Job.Id, "UnderLagning");
        var afterRepair = await GoteborgThisMonthAsync(hq);

        Assert.Equal(start.Submissions + 1, afterSubmit.Submissions);
        Assert.Equal(start.Repairs, afterSubmit.Repairs);
        Assert.Equal(start.Repairs + 1, afterRepair.Repairs);
        Assert.Equal(afterSubmit.Submissions, afterRepair.Submissions);
    }

    [Fact]
    public async Task Slitet_par_raknas_aven_nar_kunden_tackat_nej_och_ar_ingen_lagning()
    {
        var hq = await _factory.LoginClientAsync(TestAccounts.HQ);
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var (customer, created) = await _factory.NewCustomerWithJobAsync(store);
        var start = await GoteborgThisMonthAsync(hq);

        await store.CreateOfferAsync(created.Job.Id);
        var whileOpen = await GoteborgThisMonthAsync(hq);
        await customer.AnswerOfferAsync(created.Job.Id, false);
        var afterDecline = await GoteborgThisMonthAsync(hq);

        Assert.Equal(start.WornOut + 1, whileOpen.WornOut);
        // Efter nej byter jobbet status till Klar att hämta, men paret ska fortfarande räknas som slitet.
        Assert.Equal(whileOpen.WornOut, afterDecline.WornOut);
        Assert.Equal(start.Repairs, afterDecline.Repairs);
    }
}
