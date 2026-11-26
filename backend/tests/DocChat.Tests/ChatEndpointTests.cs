using System.Net;
using System.Net.Http.Json;
using DocChat.Api.Chat;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DocChat.Tests;

public class ChatEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private HttpClient CreateClient() =>
        factory.WithWebHostBuilder(b => b.ConfigureTestServices(services =>
        {
            services.RemoveAll<IChatClient>();
            services.AddSingleton<IChatClient, FakeChatClient>();
        })).CreateClient();

    [Fact]
    public async Task Returns_reply_from_chat_client()
    {
        var response = await CreateClient().PostAsJsonAsync("/api/chat", new { message = "Hi" });

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<ChatReply>();
        Assert.Equal("Fake reply", body!.Reply);
    }

    [Fact]
    public async Task Empty_message_returns_400()
    {
        var response = await CreateClient().PostAsJsonAsync("/api/chat", new { message = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

internal sealed class FakeChatClient : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
        ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, "Fake reply")));

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages,
        ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new NotImplementedException();

    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }
}