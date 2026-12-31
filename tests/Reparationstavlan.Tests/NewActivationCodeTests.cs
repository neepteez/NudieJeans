using System.Net;
using System.Net.Http.Json;
using Reparationstavlan.Api.Dtos;

namespace Reparationstavlan.Tests;

// US-1.5: en kund som tappat sin aktiveringskod kan få en ny av butiken.
public class NewActivationCodeTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public NewActivationCodeTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private static Task<HttpResponseMessage> NewCodeAsync(HttpClient client, Guid jobId) =>
        client.PostAsync($"/api/jobs/{jobId}/customer/activation-code", null);

    private Task<HttpResponseMessage> ActivateAsync(string email, string code) =>
        _factory.CreateClient().PostAsJsonAsync("/api/auth/activate",
            new ActivateRequest { Email = email, Code = code, Password = TestData.CustomerPassword });

    [Fact]
    public async Task Butik_kan_ge_en_ny_kod_och_den_gamla_slutar_galla()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var email = TestData.NewEmail();
        var created = await store.CreateJobAsync(email);
        var oldCode = created.ActivationCode!;

        var response = await NewCodeAsync(store, created.Job.Id);
        var body = await response.Content.ReadFromJsonAsync<NewActivationCodeResponse>();
        var withOld = await ActivateAsync(email, oldCode);
        var withNew = await ActivateAsync(email, body!.ActivationCode);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotEqual(oldCode, body.ActivationCode);
        Assert.Equal(HttpStatusCode.BadRequest, withOld.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withNew.StatusCode);
    }

    [Fact]
    public async Task Kund_med_aktiverat_konto_far_ingen_ny_kod()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var (_, created) = await _factory.NewCustomerWithJobAsync(store);

        var response = await NewCodeAsync(store, created.Job.Id);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Butik_pa_annan_station_far_inte_ge_ny_kod()
    {
        var goteborg = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var malmo = await _factory.LoginClientAsync(TestAccounts.StoreMalmo);
        var created = await goteborg.CreateJobAsync(TestData.NewEmail());

        var response = await NewCodeAsync(malmo, created.Job.Id);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Kund_och_utloggad_kan_inte_begara_ny_kod()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var (customer, created) = await _factory.NewCustomerWithJobAsync(store);

        var asCustomer = await NewCodeAsync(customer, created.Job.Id);
        var anonymous = await NewCodeAsync(_factory.CreateClient(), created.Job.Id);

        Assert.Equal(HttpStatusCode.Forbidden, asCustomer.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
    }
}
