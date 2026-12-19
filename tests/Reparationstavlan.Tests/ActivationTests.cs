using System.Net;
using System.Net.Http.Json;
using Reparationstavlan.Api.Dtos;

namespace Reparationstavlan.Tests;

// US-1.5 (aktivera konto) och MB-5 (ingen kan ta över någon annans konto).
public class ActivationTests : IClassFixture<ApiFactory>
{
    private const string NewPassword = "Nytt-losenord-123";
    private readonly ApiFactory _factory;

    public ActivationTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<(string Email, string Code)> NewCustomerAsync()
    {
        var store = await _factory.LoginClientAsync(TestAccounts.StoreGoteborg);
        var email = TestData.NewEmail();
        var created = await store.CreateJobAsync(email);
        Assert.False(string.IsNullOrEmpty(created.ActivationCode));
        return (email, created.ActivationCode!);
    }

    private Task<HttpResponseMessage> ActivateAsync(string email, string code, string password = NewPassword) =>
        _factory.CreateClient().PostAsJsonAsync("/api/auth/activate",
            new ActivateRequest { Email = email, Code = code, Password = password });

    private Task<HttpResponseMessage> LoginAsync(string email, string password) =>
        _factory.CreateClient().PostAsJsonAsync("/api/auth/login",
            new LoginRequest { Email = email, Password = password });

    [Fact]
    public async Task Ratt_kod_aktiverar_kontot_och_kunden_kan_logga_in()
    {
        var (email, code) = await NewCustomerAsync();

        var activate = await ActivateAsync(email, code);
        var login = await LoginAsync(email, NewPassword);

        Assert.Equal(HttpStatusCode.OK, activate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var body = await login.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.Equal("Customer", body!.Role);
    }

    [Fact]
    public async Task Fel_kod_nekas_och_kontot_forblir_inaktiverat()
    {
        var (email, _) = await NewCustomerAsync();

        var activate = await ActivateAsync(email, "AAAAAAAA");
        var login = await LoginAsync(email, NewPassword);

        Assert.Equal(HttpStatusCode.BadRequest, activate.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact]
    public async Task Anvand_kod_kan_inte_anvandas_igen()
    {
        var (email, code) = await NewCustomerAsync();
        var first = await ActivateAsync(email, code);

        var second = await ActivateAsync(email, code, "Ett-annat-losenord-1");
        var loginWithSecond = await LoginAsync(email, "Ett-annat-losenord-1");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, loginWithSecond.StatusCode);
    }

    [Fact]
    public async Task Okand_epost_nekas_med_samma_fel_som_fel_kod()
    {
        var response = await ActivateAsync("finns.inte@example.test", "AAAAAAAA");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task For_kort_losenord_nekas()
    {
        var (email, code) = await NewCustomerAsync();

        var response = await ActivateAsync(email, code, "kort");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Personalkonto_kan_inte_aktiveras_via_aktiveringen()
    {
        var response = await ActivateAsync(TestAccounts.StoreGoteborg, "AAAAAAAA");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
