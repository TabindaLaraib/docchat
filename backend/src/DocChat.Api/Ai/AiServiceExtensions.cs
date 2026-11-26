using Microsoft.Extensions.AI;
using OllamaSharp;

namespace DocChat.Api.Ai;

public sealed class AiOptions
{
    public const string SectionName = "AI";

    public string Provider { get; set; } = "Ollama";
    public string Endpoint { get; set; } = "http://localhost:11434";
    public string ChatModel { get; set; } = "llama3.2";
}

public static class AiServiceExtensions
{
    public static IServiceCollection AddAiServices(this IServiceCollection services, IConfiguration config)
    {
        var options = config.GetSection(AiOptions.SectionName).Get<AiOptions>() ?? new AiOptions();

        services.AddChatClient(_ => options.Provider switch
        {
            "Ollama" => (IChatClient)new OllamaApiClient(new Uri(options.Endpoint), options.ChatModel),
            _ => throw new InvalidOperationException($"Unknown AI provider '{options.Provider}'.")
        })
            .UseLogging(); // middleware: logs every AI call

        return services;
    }
}