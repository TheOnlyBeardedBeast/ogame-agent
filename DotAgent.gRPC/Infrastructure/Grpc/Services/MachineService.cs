using DotAgent.gRPC.Application.Agents;
using DotAgent.gRPC.Infrastructure.Grpc.Protos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace DotAgent.gRPC.Infrastructure.Grpc.Services;

public class MachineService : MachineChat.MachineChatBase
{
    private readonly OgameAgent agent;
    private const int OutboundChunkSize = 24;

    public MachineService(OgameAgent agent)
    {
        this.agent = agent;
    }

    public override async Task SendMessage(ChatRequest request, IServerStreamWriter<ChatResponse> responseStream, ServerCallContext context)
    {
        await foreach (var chunk in agent.Chat(request.Message))
        {
            if (string.IsNullOrEmpty(chunk.Content))
            {
                continue;
            }

            foreach (var part in SplitText(chunk.Content, OutboundChunkSize))
            {
                if (context.CancellationToken.IsCancellationRequested)
                {
                    return;
                }

                var responseChunk = new ChatResponse
                {
                    Response = part
                };

                await responseStream.WriteAsync(responseChunk);
            }
        }
    }

    private static IEnumerable<string> SplitText(string text, int chunkSize)
    {
        for (var i = 0; i < text.Length; i += chunkSize)
        {
            var length = Math.Min(chunkSize, text.Length - i);
            yield return text.Substring(i, length);
        }
    }

    public override async Task StreamAgent(Empty request, IServerStreamWriter<AgentStreamMessage> responseStream, ServerCallContext context)
    {

        await foreach (var chunk in agent.Output.Reader.ReadAllAsync(context.CancellationToken))
        {
            var responseChunk = new AgentStreamMessage
            {
                Content = chunk ?? "\n",
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };

            await responseStream.WriteAsync(responseChunk);
        }
    }
}