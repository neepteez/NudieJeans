using System.Net;
using System.Net.Http.Json;
using Reparationstavlan.Api.Dtos;

namespace Reparationstavlan.Tests;

// US-3.1 markera för slitet, US-3.2 svara på erbjudande, US-3.3 rabattkod och MB-4 (inga extra koder).
public class OffersTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public OffersTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<(HttpClient Store, HttpClient Customer, Guid JobId)> WornOutJobAsync()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var (customer, created) = await _factory.NewCustomerWithJobAsync(store);
        var offer = await store.CreateOfferAsync(created.Job.Id);
        Assert.Equal(HttpStatusCode.OK, offer.StatusCode);
        return (store, customer, created.Job.Id);
    }

    [Fact]
    public async Task Butik_markerar_slitet_med_motivering_och_kunden_ser_erbjudandet()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var (customer, created) = await _factory.NewCustomerWithJobAsync(store);

        var response = await store.CreateOfferAsync(created.Job.Id, "Tyget går sönder vid sömmen");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var job = await customer.GetFromJsonAsync<MyJobDetailDto>($"/api/me/jobs/{created.Job.Id}");
        Assert.Equal("ForSliten", job!.Status);
        Assert.Equal("Tyget går sönder vid sömmen", job.Offer!.Reason);
        Assert.Null(job.Offer.Answer);
    }

    [Fact]
    public async Task Slitet_kraver_inlamnat_jobb_och_bara_ett_erbjudande()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var (_, underRepair) = await _factory.NewCustomerWithJobAsync(store);
        await store.PatchStatusAsync(underRepair.Job.Id, "UnderLagning");
        var (_, wornOut) = await _factory.NewCustomerWithJobAsync(store);
        await store.CreateOfferAsync(wornOut.Job.Id);

        var notSubmitted = await store.CreateOfferAsync(underRepair.Job.Id);
        var second = await store.CreateOfferAsync(wornOut.Job.Id);

        Assert.Equal(HttpStatusCode.Conflict, notSubmitted.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Motivering_kravs()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var (_, created) = await _factory.NewCustomerWithJobAsync(store);

        var response = await store.CreateOfferAsync(created.Job.Id, "");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Butik_kan_inte_byta_status_pa_slitet_jobb()
    {
        var (store, _, jobId) = await WornOutJobAsync();

        var response = await store.PatchStatusAsync(jobId, "KlarAttHamta");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Kund_avbojer_och_status_blir_klar_att_hamta_och_butiken_ser_svaret()
    {
        var (store, customer, jobId) = await WornOutJobAsync();

        var response = await customer.AnswerOfferAsync(jobId, false);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var mine = await response.Content.ReadFromJsonAsync<MyJobDetailDto>();
        Assert.Equal("KlarAttHamta", mine!.Status);
        var storeView = await store.GetFromJsonAsync<JobDetailDto>($"/api/jobs/{jobId}");
        Assert.Equal("Declined", storeView!.Offer!.Answer);
    }

    [Fact]
    public async Task Besvarat_erbjudande_kan_inte_besvaras_igen()
    {
        var (_, customer, jobId) = await WornOutJobAsync();
        var first = await customer.AnswerOfferAsync(jobId, true);

        var second = await customer.AnswerOfferAsync(jobId, false);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        var job = await customer.GetFromJsonAsync<MyJobDetailDto>($"/api/me/jobs/{jobId}");
        Assert.Equal("Accepted", job!.Offer!.Answer);
    }

    [Fact]
    public async Task Rabattkod_skapas_en_gang_och_syns_bara_for_kunden()
    {
        var (store, customer, jobId) = await WornOutJobAsync();
        await customer.AnswerOfferAsync(jobId, true);

        var before = await customer.GetFromJsonAsync<MyJobDetailDto>($"/api/me/jobs/{jobId}");
        var customerConfirm = await customer.PostAsync($"/api/jobs/{jobId}/offer/confirm", null);
        var first = await store.PostAsync($"/api/jobs/{jobId}/offer/confirm", null);
        var firstJson = await first.Content.ReadAsStringAsync();
        var codeAfterFirst = (await customer.GetFromJsonAsync<MyJobDetailDto>($"/api/me/jobs/{jobId}"))!.DiscountCode!;
        var second = await store.PostAsync($"/api/jobs/{jobId}/offer/confirm", null);
        var codeAfterSecond = (await customer.GetFromJsonAsync<MyJobDetailDto>($"/api/me/jobs/{jobId}"))!.DiscountCode!;
        var storeView = await store.GetStringAsync($"/api/jobs/{jobId}");

        Assert.Null(before!.DiscountCode);
        Assert.Equal(HttpStatusCode.Forbidden, customerConfirm.StatusCode);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.StartsWith("RAB-", codeAfterFirst.Code);
        Assert.Equal(20, codeAfterFirst.Percent);
        // MB-4: bekräftas det igen skapas ingen ny kod.
        Assert.Equal(codeAfterFirst.Code, codeAfterSecond.Code);
        // Matrisen i docs/06: butiken ser inte rabattkoden, bara att den är skapad.
        var storeJob = await first.Content.ReadFromJsonAsync<JobDetailDto>();
        Assert.True(storeJob!.DiscountCodeCreated);
        Assert.DoesNotContain("RAB-", firstJson);
        Assert.DoesNotContain("RAB-", storeView);
    }

    [Fact]
    public async Task Bekraftelse_utan_accepterat_erbjudande_nekas()
    {
        var (store, customer, jobId) = await WornOutJobAsync();

        var unanswered = await store.PostAsync($"/api/jobs/{jobId}/offer/confirm", null);
        await customer.AnswerOfferAsync(jobId, false);
        var declined = await store.PostAsync($"/api/jobs/{jobId}/offer/confirm", null);

        Assert.Equal(HttpStatusCode.Conflict, unanswered.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, declined.StatusCode);
    }
}
