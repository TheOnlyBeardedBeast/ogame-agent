using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace DotAgent.gRPC.Application.Agents;

public partial class OgameAgent
{
    public IAsyncEnumerable<StreamingChatMessageContent> Chat(string message)
    {
        chatHistory.Clear();
        chatHistory.AddUserMessage(message);

        var chat = kernel.GetRequiredService<IChatCompletionService>(LlamaServiceId);

        var settings = new OpenAIPromptExecutionSettings
        {
            ServiceId = LlamaServiceId,
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
        };

        return chat.GetStreamingChatMessageContentsAsync(chatHistory, settings, kernel);
    }
}