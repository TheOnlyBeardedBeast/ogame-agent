import 'package:grpc/grpc.dart';
import 'package:agent_view/grpc/machine.pbgrpc.dart';
import 'package:protobuf/well_known_types/google/protobuf/empty.pb.dart';

class AgentService {
  late ClientChannel _channel;
  late MachineChatClient _client;
  bool _initialized = false;

  AgentService();

  /// Initialize the gRPC channel and client
  Future<void> init({String host = 'localhost', int port = 5118}) async {
    if (_initialized) return;

    _channel = ClientChannel(
      host,
      port: port,
      options: const ChannelOptions(credentials: ChannelCredentials.insecure()),
    );

    _client = MachineChatClient(_channel);
    _initialized = true;
  }

  /// Send a message to the agent and get a response
  Future<ResponseStream<ChatResponse>> sendMessage(String message) async {
    if (!_initialized) {
      throw Exception('AgentService not initialized. Call init() first.');
    }

    final request = ChatRequest(message: message);
    return _client.sendMessage(request);
  }

  /// Stream agent output
  Stream<AgentStreamMessage> streamAgent() {
    if (!_initialized) {
      throw Exception('AgentService not initialized. Call init() first.');
    }

    return _client.streamAgent(Empty());
  }

  /// Close the channel
  Future<void> close() async {
    await _channel.shutdown();
    _initialized = false;
  }

  /// Check if service is initialized
  bool get isInitialized => _initialized;
}
