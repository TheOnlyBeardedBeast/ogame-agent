# DotAgent

DotAgent is an AI-assisted OGame automation project with:

- a **.NET 9 gRPC backend** (`DotAgent.gRPC`) that runs the game agent cycle, browser automation, and model orchestration
- a **Flutter desktop client** (`agent_view`) for chat + live cycle output streaming

## Cycle Flow & Self-Reflection

Each commander cycle is designed as a structured loop with reflection before scheduling the next execution.

### 1) Pre-check and context setup

- The agent checks whether a building/research is already in progress.
  - If yes, it skips decision-making and only schedules the next run.
- The cycle context is prepared from:
  - current `MainGoal`
  - previous `NextRunSuggestion` (if available)

### 2) Five execution phases

The agent runs these phases in order and streams output live through gRPC:

1. Resource status
2. Building/facility status
3. Research status
4. Building action selection/execution
5. Research action selection/execution

All visible phase chunks are appended into a single **cycle transcript** used for reflection.

### 3) Self-reflection: cycle summary

After the five phases, the agent asks the model to summarize what happened in the run.

- Output is stored in memory as `LastActionSummary`
- A timestamped line is appended to `data/cycle_summaries.log`

This creates a compact historical trace of decisions and outcomes across runs.

### 4) Self-reflection: next-run suggestion generation

The agent then generates **one concise, actionable suggestion** for the next cycle based only on the transcript and current goal.

Prompt constraints require the suggestion to be grounded in:

- actions taken in the cycle
- resource/energy situation
- available vs blocked buildings/research

Result handling:

- Saved in memory as `NextRunSuggestion`
- Persisted to `data/next_suggestion.txt`
- Injected as system context at the start of the next cycle

If the model returns an empty suggestion, the agent uses a safe fallback recommendation.

### 5) Goal handoff and scheduling

- If a `FutureGoal` was set, it becomes the new `MainGoal` after the cycle.
- The next cycle execution time is computed and scheduled with TickerQ.

This loop allows the agent to iteratively improve decisions using short-term memory from its own previous run.

## Project Structure

- `DotAgent.sln` — solution entry
- `DotAgent.gRPC/` — backend service, gRPC API, Semantic Kernel agent, Playwright game tooling
- `agent_view/` — Flutter UI client using gRPC
- `generate.sh` — helper script to regenerate Dart gRPC files from proto

## How It Works

### Backend (`DotAgent.gRPC`)

- Hosts a gRPC service (`MachineChat`) with:
  - `SendMessage` (streamed chat responses)
  - `StreamAgent` (live OGame cycle output stream)
- Uses **Semantic Kernel** with two named chat-completion services:
  - `moonshot` service id (game cycle + strategy)
  - `llama` service id (interactive chat)
- Runs an autonomous OGame commander cycle that:
  1. Reads resources/buildings/research state from the game
  2. Chooses next building/research actions
  3. Executes tools via Playwright
  4. Summarizes and schedules next cycle via TickerQ

### Game Tooling

- Browser automation is implemented with **Microsoft.Playwright**.
- Tooling lives under `DotAgent.gRPC/Infrastructure/Game/`.
- JS scrapers under `DotAgent.gRPC/Infrastructure/Game/Scripts/` extract resources, buildings, and research details.

### Flutter Client (`agent_view`)

- Displays a split view:
  - chat panel (user ↔ agent)
  - OGame cycle output panel (live stream)
- Connect/disconnect control for the agent output stream
- Uses generated Dart gRPC stubs from `machine.proto`

## Prerequisites

- **.NET SDK 9.0+**
- **Flutter SDK** (with Dart)
- **protoc** (for regenerating Dart gRPC files)
- A local or remote OpenAI-compatible endpoint + model access
- Playwright browser dependencies (handled by Playwright tooling/runtime)

## Environment Configuration

Backend reads environment variables (via `DotNetEnv`):

- `API_KEY` — provider API key
- `GAME_MODEL` — model id used for game cycle (`moonshot` service)
- `CHAT_MODEL` — model id used for chat (`llama` service)
- `LLM_ENDPOINT` — OpenAI-compatible base URL (defaults to `https://api.groq.com/openai/v1`)

Create a `.env` file inside `DotAgent.gRPC/` (or set system env vars):

```env
API_KEY=your_api_key
GAME_MODEL=moonshotai/kimi-k2-instruct
CHAT_MODEL=meta-llama-3.1-8b-instruct
LLM_ENDPOINT=https://api.groq.com/openai/v1
```

> `.env` files are ignored by git (`.gitignore`).

## Run the Backend

From repo root:

```bash
cd DotAgent.gRPC
dotnet restore
dotnet run
```

Default gRPC host/port is configured by ASP.NET Core launch settings (current client expects `localhost:5118`).

## Run the Flutter Client

From repo root:

```bash
cd agent_view
flutter pub get
flutter run
```

## Regenerate Dart gRPC Files

If you update `machine.proto`, regenerate client stubs:

```bash
./generate.sh
```

Script command (reference):

```bash
protoc -I=./DotAgent.gRPC/Infrastructure/Grpc/Protos --dart_out="grpc:./agent_view/lib/grpc" machine.proto --experimental_allow_proto3_optional
```

## gRPC Contract

Proto file:

- `DotAgent.gRPC/Infrastructure/Grpc/Protos/machine.proto`

Main service:

- `rpc SendMessage (ChatRequest) returns (stream ChatResponse)`
- `rpc StreamAgent (google.protobuf.Empty) returns (stream AgentStreamMessage)`

## Security Notes

- Do **not** commit real API keys.
- Keep `user-data/` (browser session state) local and private.
- Prefer environment variables over hardcoded credentials.

## Development Notes

- Backend startup initializes browser context and starts one commander cycle.
- Cycle scheduling is managed through TickerQ.
- OGame tool methods are lock-protected to avoid concurrent tool collisions in a singleton tool instance.

## License

No license file is currently included. Add one before publishing publicly if needed.
