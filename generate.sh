export PATH="$PATH:$HOME/.pub-cache/bin"
protoc -I=./DotAgent.gRPC/Infrastructure/Grpc/Protos --dart_out="grpc:./agent_view/lib/grpc" machine.proto --experimental_allow_proto3_optional