// This is a generated file - do not edit.
//
// Generated from machine.proto.

// @dart = 3.3

// ignore_for_file: annotate_overrides, camel_case_types, comment_references
// ignore_for_file: constant_identifier_names
// ignore_for_file: curly_braces_in_flow_control_structures
// ignore_for_file: deprecated_member_use_from_same_package, library_prefixes
// ignore_for_file: non_constant_identifier_names, prefer_relative_imports
// ignore_for_file: unused_import

import 'dart:convert' as $convert;
import 'dart:core' as $core;
import 'dart:typed_data' as $typed_data;

@$core.Deprecated('Use chatRequestDescriptor instead')
const ChatRequest$json = {
  '1': 'ChatRequest',
  '2': [
    {'1': 'message', '3': 1, '4': 1, '5': 9, '10': 'message'},
    {
      '1': 'metadata',
      '3': 2,
      '4': 3,
      '5': 11,
      '6': '.machine.ChatRequest.MetadataEntry',
      '10': 'metadata'
    },
  ],
  '3': [ChatRequest_MetadataEntry$json],
};

@$core.Deprecated('Use chatRequestDescriptor instead')
const ChatRequest_MetadataEntry$json = {
  '1': 'MetadataEntry',
  '2': [
    {'1': 'key', '3': 1, '4': 1, '5': 9, '10': 'key'},
    {'1': 'value', '3': 2, '4': 1, '5': 9, '10': 'value'},
  ],
  '7': {'7': true},
};

/// Descriptor for `ChatRequest`. Decode as a `google.protobuf.DescriptorProto`.
final $typed_data.Uint8List chatRequestDescriptor = $convert.base64Decode(
    'CgtDaGF0UmVxdWVzdBIYCgdtZXNzYWdlGAEgASgJUgdtZXNzYWdlEj4KCG1ldGFkYXRhGAIgAy'
    'gLMiIubWFjaGluZS5DaGF0UmVxdWVzdC5NZXRhZGF0YUVudHJ5UghtZXRhZGF0YRo7Cg1NZXRh'
    'ZGF0YUVudHJ5EhAKA2tleRgBIAEoCVIDa2V5EhQKBXZhbHVlGAIgASgJUgV2YWx1ZToCOAE=');

@$core.Deprecated('Use chatResponseDescriptor instead')
const ChatResponse$json = {
  '1': 'ChatResponse',
  '2': [
    {'1': 'response', '3': 1, '4': 1, '5': 9, '10': 'response'},
    {'1': 'suggestions', '3': 2, '4': 3, '5': 9, '10': 'suggestions'},
    {'1': 'confidence_score', '3': 3, '4': 1, '5': 5, '10': 'confidenceScore'},
  ],
};

/// Descriptor for `ChatResponse`. Decode as a `google.protobuf.DescriptorProto`.
final $typed_data.Uint8List chatResponseDescriptor = $convert.base64Decode(
    'CgxDaGF0UmVzcG9uc2USGgoIcmVzcG9uc2UYASABKAlSCHJlc3BvbnNlEiAKC3N1Z2dlc3Rpb2'
    '5zGAIgAygJUgtzdWdnZXN0aW9ucxIpChBjb25maWRlbmNlX3Njb3JlGAMgASgFUg9jb25maWRl'
    'bmNlU2NvcmU=');

@$core.Deprecated('Use agentStreamMessageDescriptor instead')
const AgentStreamMessage$json = {
  '1': 'AgentStreamMessage',
  '2': [
    {'1': 'content', '3': 1, '4': 1, '5': 9, '10': 'content'},
    {'1': 'timestamp', '3': 2, '4': 1, '5': 3, '10': 'timestamp'},
  ],
};

/// Descriptor for `AgentStreamMessage`. Decode as a `google.protobuf.DescriptorProto`.
final $typed_data.Uint8List agentStreamMessageDescriptor = $convert.base64Decode(
    'ChJBZ2VudFN0cmVhbU1lc3NhZ2USGAoHY29udGVudBgBIAEoCVIHY29udGVudBIcCgl0aW1lc3'
    'RhbXAYAiABKANSCXRpbWVzdGFtcA==');
