using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Reparationstavlan.Api.Dtos;
using Reparationstavlan.Infrastructure;

namespace Reparationstavlan.Tests;

public static class TestData
{
    public const string CustomerPassword = "Nytt-losenord-123";

    public static string NewEmail() => $"kund-{Guid.NewGuid():N}@example.test";
    public static DateOnly InDays(int days) => DateOnly.FromDateTime(DateTime.UtcNow).AddDays(days);
}

public static class TestClientExtensions
{
    /// <summary>Loggar in med ett testkonto och returnerar en klient med token.</summary>
    public static async Task<HttpClient> LoginClientAsync(
        this ApiFactory factory, string email, string password = DbSeeder.TestPassword)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest { Email = email, Password = password });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!.Token);
        return client;
    }

    /// <summary>Butiken registrerar en inlämning och förväntar sig 201.</summary>
    public static async Task<CreateJobResponse> CreateJobAsync(
        this HttpClient store, string customerEmail, DateOnly? estimatedReady = null)
    {
        var response = await store.PostAsJsonAsync("/api/jobs", new CreateJobRequest
        {
            CustomerEmail = customerEmail,
            CustomerName = "Testkund (påhittad)",
            Damage = "Hål på knät",
            EstimatedReady = estimatedReady ?? TestData.InDays(14)
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<CreateJobResponse>())!;
    }

    public static Task<HttpResponseMessage> PatchStatusAsync(this HttpClient client, Guid jobId, string newStatus) =>
        client.PatchAsync($"/api/jobs/{jobId}/status",
            JsonContent.Create(new ChangeStatusRequest { NewStatus = newStatus }));

    /// <summary>Skapar en ny kund med ett jobb, aktiverar kontot och returnerar kundens inloggade klient.</summary>
    public static async Task<(HttpClient Customer, CreateJobResponse Created)> NewCustomerWithJobAsync(
        this ApiFactory factory, HttpClient store, DateOnly? estimatedReady = null)
    {
        var email = TestData.NewEmail();
        var created = await store.CreateJobAsync(email, estimatedReady);
        var activate = await factory.CreateClient().PostAsJsonAsync("/api/auth/activate",
            new ActivateRequest { Email = email, Code = created.ActivationCode!, Password = TestData.CustomerPassword });
        activate.EnsureSuccessStatusCode();
        var customer = await factory.LoginClientAsync(email, TestData.CustomerPassword);
        return (customer, created);
    }

    public static Task<HttpResponseMessage> CreateOfferAsync(this HttpClient store, Guid jobId, string reason = "Tyget är för slitet") =>
        store.PostAsJsonAsync($"/api/jobs/{jobId}/offer", new CreateOfferRequest { Reason = reason });

    public static Task<HttpResponseMessage> AnswerOfferAsync(this HttpClient customer, Guid jobId, bool accept) =>
        customer.PostAsJsonAsync($"/api/me/jobs/{jobId}/offer-answer", new AnswerOfferRequest { Accept = accept });
}
