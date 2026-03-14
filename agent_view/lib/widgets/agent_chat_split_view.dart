import 'dart:async';

import 'package:agent_view/services/agent_service.dart';
import 'package:flutter/material.dart';

class AgentChatSplitView extends StatefulWidget {
  const AgentChatSplitView({super.key});

  @override
  State<AgentChatSplitView> createState() => _AgentChatSplitViewState();
}

class _AgentChatSplitViewState extends State<AgentChatSplitView> {
  final agentService = AgentService();
  final TextEditingController _messageController = TextEditingController();
  StreamSubscription? _agentStreamSubscription;
  bool _isDisposed = false;
  bool _isSending = false;
  bool _isConnectingStream = false;
  bool _isStreamConnected = false;

  final List<_ChatMessage> _chatMessages = [];

  late String _ogameOutput;

  @override
  void initState() {
    super.initState();
    _ogameOutput = 'OGame Agent Output\n\n';
  }

  Future<void> _connectAgentStream() async {
    if (_isDisposed || _isConnectingStream || _isStreamConnected) {
      return;
    }

    setState(() {
      _isConnectingStream = true;
    });

    try {
      await _agentStreamSubscription?.cancel();
      await agentService.init(host: 'localhost', port: 5118);

      _agentStreamSubscription = agentService.streamAgent().listen(
        (message) {
          if (!mounted) {
            return;
          }

          if (message.content.contains("[1/5] Resource status")) {
            setState(() {
              _ogameOutput = message.content;
            });

            return;
          }

          setState(() {
            _ogameOutput += message.content;
          });
        },
        onError: (error) {
          if (!mounted) {
            return;
          }

          setState(() {
            _isStreamConnected = false;
            _ogameOutput = '\n[Stream error: $error]\n';
          });
        },
        onDone: () {
          if (!mounted) {
            return;
          }

          setState(() {
            _isStreamConnected = false;
            _ogameOutput += '\n[Stream closed]\n';
          });
        },
        cancelOnError: true,
      );

      if (mounted) {
        setState(() {
          _isStreamConnected = true;
        });
      }
    } catch (error) {
      if (!mounted) {
        return;
      }

      setState(() {
        _isStreamConnected = false;
        _ogameOutput += '\n[Connection failed] $error\n';
      });
    } finally {
      if (mounted) {
        setState(() {
          _isConnectingStream = false;
        });
      }
    }
  }

  Future<void> _disconnectAgentStream() async {
    await _agentStreamSubscription?.cancel();
    _agentStreamSubscription = null;

    if (!mounted) {
      return;
    }

    setState(() {
      _isStreamConnected = false;
      _isConnectingStream = false;
      _ogameOutput += '\n[Stream disconnected]\n';
    });
  }

  @override
  void dispose() {
    _isDisposed = true;
    _agentStreamSubscription?.cancel();
    agentService.close();
    _messageController.dispose();
    super.dispose();
  }

  Future<void> _sendMessage() async {
    if (_isSending) {
      return;
    }

    final text = _messageController.text.trim();
    if (text.isEmpty) {
      return;
    }

    _messageController.clear();

    var agentMessageIndex = -1;

    setState(() {
      _chatMessages.add(_ChatMessage(sender: 'User', text: text));
      _chatMessages.add(const _ChatMessage(sender: 'Agent', text: ''));
      agentMessageIndex = _chatMessages.length - 1;
      _isSending = true;
    });

    final responseBuffer = StringBuffer();

    try {
      await agentService.init(host: 'localhost', port: 5118);
      final responseStream = await agentService.sendMessage(text);

      final completion = Completer<void>();
      late final StreamSubscription subscription;
      subscription = responseStream.listen(
        (chunk) {
          if (!mounted) {
            return;
          }

          final content = chunk.response;
          if (content.isEmpty) {
            return;
          }

          responseBuffer.write(content);
          setState(() {
            _chatMessages[agentMessageIndex] = _ChatMessage(
              sender: 'Agent',
              text: responseBuffer.toString(),
            );
          });
        },
        onError: (error) {
          if (!mounted) {
            completion.complete();
            return;
          }

          setState(() {
            _chatMessages[agentMessageIndex] = _ChatMessage(
              sender: 'Agent',
              text: 'Error: $error',
            );
          });

          if (!completion.isCompleted) {
            completion.complete();
          }
        },
        onDone: () {
          if (!completion.isCompleted) {
            completion.complete();
          }
        },
        cancelOnError: true,
      );

      await completion.future;
      await subscription.cancel();

      if (mounted && responseBuffer.isEmpty) {
        setState(() {
          _chatMessages[agentMessageIndex] = const _ChatMessage(
            sender: 'Agent',
            text: '[No response from agent]',
          );
        });
      }
    } catch (error) {
      if (!mounted) {
        return;
      }

      setState(() {
        _chatMessages[agentMessageIndex] = _ChatMessage(
          sender: 'Agent',
          text: 'Error: $error',
        );
      });
    } finally {
      if (mounted) {
        setState(() {
          _isSending = false;
        });
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    return Row(
      children: [
        Expanded(
          flex: 1,
          child: _ChatPanel(
            chatMessages: _chatMessages,
            messageController: _messageController,
            isSending: _isSending,
            onSend: _sendMessage,
          ),
        ),
        Expanded(
          flex: 1,
          child: _OgameOutputPanel(
            output: _ogameOutput,
            isConnectingStream: _isConnectingStream,
            isStreamConnected: _isStreamConnected,
            onConnect: _connectAgentStream,
            onDisconnect: _disconnectAgentStream,
          ),
        ),
      ],
    );
  }
}

class _ChatPanel extends StatelessWidget {
  const _ChatPanel({
    required this.chatMessages,
    required this.messageController,
    required this.isSending,
    required this.onSend,
  });

  final List<_ChatMessage> chatMessages;
  final TextEditingController messageController;
  final bool isSending;
  final Future<void> Function() onSend;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return Card(
      margin: const EdgeInsets.all(12),
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Column(
          children: [
            Align(
              alignment: Alignment.centerLeft,
              child: Text('Chat', style: theme.textTheme.titleLarge),
            ),
            const SizedBox(height: 12),
            Expanded(child: _ChatMessageList(messages: chatMessages)),
            const SizedBox(height: 12),
            _ChatInputBar(
              controller: messageController,
              isSending: isSending,
              onSend: onSend,
            ),
          ],
        ),
      ),
    );
  }
}

class _ChatMessageList extends StatelessWidget {
  const _ChatMessageList({required this.messages});

  final List<_ChatMessage> messages;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return ListView.builder(
      itemCount: messages.length,
      itemBuilder: (context, index) {
        final message = messages[index];
        final isUser = message.sender == 'User';

        return Align(
          alignment: isUser ? Alignment.centerRight : Alignment.centerLeft,
          child: Container(
            margin: const EdgeInsets.symmetric(vertical: 4),
            padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
            decoration: BoxDecoration(
              color: isUser
                  ? theme.colorScheme.primaryContainer
                  : theme.colorScheme.surfaceContainerHighest,
              borderRadius: BorderRadius.circular(12),
            ),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(message.sender, style: theme.textTheme.labelMedium),
                const SizedBox(height: 2),
                Text(message.text),
              ],
            ),
          ),
        );
      },
    );
  }
}

class _ChatInputBar extends StatelessWidget {
  const _ChatInputBar({
    required this.controller,
    required this.isSending,
    required this.onSend,
  });

  final TextEditingController controller;
  final bool isSending;
  final Future<void> Function() onSend;

  @override
  Widget build(BuildContext context) {
    return IntrinsicHeight(
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Expanded(
            child: TextField(
              controller: controller,
              minLines: 1,
              maxLines: 4,
              decoration: const InputDecoration(
                hintText: 'Type a message...',
                border: OutlineInputBorder(),
              ),
              onSubmitted: (_) {
                if (!isSending) {
                  onSend();
                }
              },
            ),
          ),
          const SizedBox(width: 8),
          FilledButton(
            onPressed: isSending ? null : () => onSend(),
            child: Text(isSending ? 'Sending...' : 'Send'),
          ),
        ],
      ),
    );
  }
}

class _OgameOutputPanel extends StatelessWidget {
  const _OgameOutputPanel({
    required this.output,
    required this.isConnectingStream,
    required this.isStreamConnected,
    required this.onConnect,
    required this.onDisconnect,
  });

  final String output;
  final bool isConnectingStream;
  final bool isStreamConnected;
  final Future<void> Function() onConnect;
  final Future<void> Function() onDisconnect;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return Card(
      margin: const EdgeInsets.only(top: 12, right: 12, bottom: 12),
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Expanded(
                  child: Text(
                    'OGame Agent Output',
                    style: theme.textTheme.titleLarge,
                  ),
                ),
                const SizedBox(width: 8),
                FilledButton(
                  onPressed: isConnectingStream
                      ? null
                      : isStreamConnected
                      ? () => onDisconnect()
                      : () => onConnect(),
                  child: Text(
                    isConnectingStream
                        ? 'Connecting...'
                        : isStreamConnected
                        ? 'Disconnect'
                        : 'Connect',
                  ),
                ),
              ],
            ),
            const SizedBox(height: 12),
            Expanded(child: SingleChildScrollView(child: Text(output))),
          ],
        ),
      ),
    );
  }
}

class _ChatMessage {
  const _ChatMessage({required this.sender, required this.text});

  final String sender;
  final String text;
}
