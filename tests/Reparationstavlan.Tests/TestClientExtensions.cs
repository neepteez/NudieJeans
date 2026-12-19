using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Reparationstavlan.Api.Dtos;
using Reparationstavlan.Infrastructure;

namespace Reparationstavlan.Tests;

public static class TestData
{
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
}
