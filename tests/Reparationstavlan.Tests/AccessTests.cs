using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Reparationstavlan.Api.Dtos;
using Reparationstavlan.Infrastructure;

namespace Reparationstavlan.Tests;

// MB-3 (utan inloggning 401, HQ nekas persondata) och MB-2-principen (butik ser bara sin egen station).
public class AccessTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public AccessTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<HttpClient> ClientForAsync(string email)
    {
        var client = _factory.CreateClient();
        var login = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest { Email = email, Password = DbSeeder.TestPassword });
        login.EnsureSuccessStatusCode();
        var body = await login.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!.Token);
        return client;
    }

    [Fact]
    public async Task Personal_endpoint_utan_inloggning_ger_401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/jobs");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Ogiltig_token_ger_401()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "inte-en-riktig-token");

        var response = await client.GetAsync("/api/jobs");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Huvudkontoret_nekas_personal_endpoint_med_403()
    {
        var client = await ClientForAsync(TestAccounts.HQ);

        var response = await client.GetAsync("/api/jobs");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Kund_nekas_personal_endpoint_med_403()
    {
        var client = await ClientForAsync(TestAccounts.Customer);

        var response = await client.GetAsync("/api/jobs");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Butik_ser_bara_jobb_pa_sin_egen_station()
    {
        var goteborg = await ClientForAsync(TestAccounts.StoreGoteborg);
        var malmo = await ClientForAsync(TestAccounts.StoreMalmo);

        var goteborgJobs = await goteborg.GetFromJsonAsync<List<JobListItemDto>>("/api/jobs");
        var malmoJobs = await malmo.GetFromJsonAsync<List<JobListItemDto>>("/api/jobs");

        Assert.Contains(goteborgJobs!, j => j.Code == "NJ-1001");
        Assert.Empty(malmoJobs!);
    }

    [Fact]
    public async Task Me_utan_token_ger_401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_med_token_visar_inloggad_roll()
    {
        var client = await ClientForAsync(TestAccounts.Customer);

        var me = await client.GetFromJsonAsync<JsonElement>("/api/me");

        Assert.Equal("Customer", me.GetProperty("role").GetString());
    }
}
