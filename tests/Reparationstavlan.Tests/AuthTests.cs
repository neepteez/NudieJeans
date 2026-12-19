using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Reparationstavlan.Api.Dtos;
using Reparationstavlan.Infrastructure;

namespace Reparationstavlan.Tests;

// US-2.3 Logga in: rätt uppgifter ger token, fel uppgifter ger ett neutralt fel.
public class AuthTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public AuthTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private Task<HttpResponseMessage> LoginAsync(string email, string password) =>
        _client.PostAsJsonAsync("/api/auth/login", new LoginRequest { Email = email, Password = password });

    [Fact]
    public async Task Login_med_ratt_uppgifter_ger_token_och_roll()
    {
        var response = await LoginAsync(TestAccounts.StoreGoteborg, DbSeeder.TestPassword);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body!.Token));
        Assert.Equal("Store", body.Role);
    }

    [Fact]
    public async Task Login_med_fel_losenord_ger_401()
    {
        var response = await LoginAsync(TestAccounts.StoreGoteborg, "fel-losenord");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_ger_samma_neutrala_fel_for_okand_epost_och_fel_losenord()
    {
        var wrongPassword = await LoginAsync(TestAccounts.StoreGoteborg, "fel-losenord");
        var unknownEmail = await LoginAsync("finns.inte@example.test", "fel-losenord");

        Assert.Equal(HttpStatusCode.Unauthorized, unknownEmail.StatusCode);

        var a = await wrongPassword.Content.ReadFromJsonAsync<JsonElement>();
        var b = await unknownEmail.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(a.GetProperty("title").GetString(), b.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Login_med_tomma_falt_ger_400()
    {
        var response = await LoginAsync("", "");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
