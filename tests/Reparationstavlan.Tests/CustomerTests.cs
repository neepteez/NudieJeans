using System.Net;
using System.Net.Http.Json;
using Reparationstavlan.Api.Dtos;

namespace Reparationstavlan.Tests;

// US-1.2 följa status, US-1.3 se klar senast, MB-1 (andra kunders jobb ger 404).
public class CustomerTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public CustomerTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Kund_ser_bara_sina_egna_jobb()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var (customer, created) = await _factory.NewCustomerWithJobAsync(store);
        var seeded = await _factory.LoginClientAsync(TestAccounts.Customer);

        var mine = await customer.GetFromJsonAsync<List<MyJobListItemDto>>("/api/me/jobs");
        var seededMine = await seeded.GetFromJsonAsync<List<MyJobListItemDto>>("/api/me/jobs");

        Assert.Single(mine!);
        Assert.Equal(created.Job.Id, mine![0].Id);
        Assert.DoesNotContain(seededMine!, j => j.Id == created.Job.Id);
        Assert.Contains(seededMine!, j => j.Code == "NJ-1001");
    }

    [Fact]
    public async Task Kund_ser_status_station_klar_senast_och_historik()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var ready = TestData.InDays(21);
        var (customer, created) = await _factory.NewCustomerWithJobAsync(store, ready);
        await store.PatchStatusAsync(created.Job.Id, "UnderLagning");

        var job = await customer.GetFromJsonAsync<MyJobDetailDto>($"/api/me/jobs/{created.Job.Id}");

        Assert.Equal("UnderLagning", job!.Status);
        Assert.Equal("Göteborg", job.Station);
        Assert.Equal(ready, job.EstimatedReady);
        Assert.Equal(new[] { "Inlamnad", "UnderLagning" }, job.History.Select(h => h.Status).ToArray());
    }

    [Fact]
    public async Task Annan_kunds_jobb_ger_404_och_inga_uppgifter()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var (_, created) = await _factory.NewCustomerWithJobAsync(store);
        var other = await _factory.LoginClientAsync(TestAccounts.Customer);

        var read = await other.GetAsync($"/api/me/jobs/{created.Job.Id}");
        var answer = await other.AnswerOfferAsync(created.Job.Id, true);

        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, answer.StatusCode);
        Assert.DoesNotContain("Testkund", await read.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Personal_nekas_kundens_endpoints_med_403()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);

        var response = await store.GetAsync("/api/me/jobs");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Kundens_endpoints_utan_inloggning_ger_401()
    {
        var response = await _factory.CreateClient().GetAsync("/api/me/jobs");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
