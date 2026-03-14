// This is a generated file - do not edit.
//
// Generated from machine.proto.

// @dart = 3.3

// ignore_for_file: annotate_overrides, camel_case_types, comment_references
// ignore_for_file: constant_identifier_names
// ignore_for_file: curly_braces_in_flow_control_structures
// ignore_for_file: deprecated_member_use_from_same_package, library_prefixes
// ignore_for_file: non_constant_identifier_names, prefer_relative_imports

import 'dart:async' as $async;
import 'dart:core' as $core;

import 'package:grpc/service_api.dart' as $grpc;
import 'package:protobuf/protobuf.dart' as $pb;
import 'package:protobuf/well_known_types/google/protobuf/empty.pb.dart' as $1;

import 'machine.pb.dart' as $0;

export 'machine.pb.dart';

/// AI Agent service for machine control
@$pb.GrpcServiceName('machine.MachineChat')
class MachineChatClient extends $grpc.Client {
  /// The hostname for this service.
  static const $core.String defaultHost = '';

  /// OAuth scopes needed for the client.
  static const $core.List<$core.String> oauthScopes = [
    '',
  ];

  MachineChatClient(super.channel, {super.options, super.interceptors});

  /// Send a single message and receive a response
  $grpc.ResponseStream<$0.ChatResponse> sendMessage(
    $0.ChatRequest request, {
    $grpc.CallOptions? options,
  }) {
    return $createStreamingCall(
        _$sendMessage, $async.Stream.fromIterable([request]),
        options: options);
  }

  /// Stream agent output
  $grpc.ResponseStream<$0.AgentStreamMessage> streamAgent(
    $1.Empty request, {
    $grpc.CallOptions? options,
  }) {
    return $createStreamingCall(
        _$streamAgent, $async.Stream.fromIterable([request]),
        options: options);
  }

  // method descriptors

  static final _$sendMessage =
      $grpc.ClientMethod<$0.ChatRequest, $0.ChatResponse>(
          '/machine.MachineChat/SendMessage',
          ($0.ChatRequest value) => value.writeToBuffer(),
          $0.ChatResponse.fromBuffer);
  static final _$streamAgent =
      $grpc.ClientMethod<$1.Empty, $0.AgentStreamMessage>(
          '/machine.MachineChat/StreamAgent',
          ($1.Empty value) => value.writeToBuffer(),
          $0.AgentStreamMessage.fromBuffer);
}

@$pb.GrpcServiceName('machine.MachineChat')
abstract class MachineChatServiceBase extends $grpc.Service {
  $core.String get $name => 'machine.MachineChat';

  MachineChatServiceBase() {
    $addMethod($grpc.ServiceMethod<$0.ChatRequest, $0.ChatResponse>(
        'SendMessage',
        sendMessage_Pre,
        false,
        true,
        ($core.List<$core.int> value) => $0.ChatRequest.fromBuffer(value),
        ($0.ChatResponse value) => value.writeToBuffer()));
    $addMethod($grpc.ServiceMethod<$1.Empty, $0.AgentStreamMessage>(
        'StreamAgent',
        streamAgent_Pre,
        false,
        true,
        ($core.List<$core.int> value) => $1.Empty.fromBuffer(value),
        ($0.AgentStreamMessage value) => value.writeToBuffer()));
  }

  $async.Stream<$0.ChatResponse> sendMessage_Pre(
      $grpc.ServiceCall $call, $async.Future<$0.ChatRequest> $request) async* {
    yield* sendMessage($call, await $request);
  }

  $async.Stream<$0.ChatResponse> sendMessage(
      $grpc.ServiceCall call, $0.ChatRequest request);

  $async.Stream<$0.AgentStreamMessage> streamAgent_Pre(
      $grpc.ServiceCall $call, $async.Future<$1.Empty> $request) async* {
    yield* streamAgent($call, await $request);
  }

  $async.Stream<$0.AgentStreamMessage> streamAgent(
      $grpc.ServiceCall call, $1.Empty request);
}
