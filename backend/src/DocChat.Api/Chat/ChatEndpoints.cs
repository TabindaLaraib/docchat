using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.AI;

namespace DocChat.Api.Chat;

public sealed record ChatRequest(string Message);
public sealed record ChatReply(string Reply);

public static class ChatEndpoints
{
    private const int MaxMessageLength = 2000;

    public static IEndpointRouteBuilder MapChatEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/chat", SendMessage).WithTags("Chat");
        return app;
    }

    private static async Task<Results<Ok<ChatReply>, ValidationProblem>> SendMessage(
        ChatRequest request, IChatClient chatClient, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message) || request.Message.Length > MaxMessageLength)
        {
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
            {
                ["message"] = [$"Message is required and must be under {MaxMessageLength} characters."]
            });
        }

        List<ChatMessage> messages =
        [
            new(ChatRole.System, "You are DocChat, a friendly and concise assistant."),
            new(ChatRole.User, request.Message)
        ];

        var response = await chatClient.GetResponseAsync(messages, cancellationToken: ct);
        return TypedResults.Ok(new ChatReply(response.Text));
    }
}