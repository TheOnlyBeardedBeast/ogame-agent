Excited to share **OGame Agent** — an AI-powered autonomous commander I built to plan, execute, and continuously improve game-cycle decisions in OGame. 🤖🚀

This project combines real-time game automation with agent reasoning:

- Autonomous 5-phase cycle: resource scan → building status → research status → build action → research action
- Dual-model routing with Semantic Kernel:
  - `moonshot` for strategic game-cycle planning/execution
  - `llama` for interactive chat
- Live gRPC streaming so the UI shows cycle output in real time
- Playwright-based browser tools for actual in-game actions (build/research)
- Tool-level locking to prevent collisions across concurrent agent calls

💡 **Self-reflection loop:**  
After every cycle, the agent builds a transcript, summarizes what happened, and generates **one actionable suggestion for the next run**. That suggestion is persisted and injected into the next cycle’s context, so the agent learns iteratively from its own prior behavior.

Tech stack highlights:

- Backend: .NET 9 + gRPC + Semantic Kernel + TickerQ
- Automation: Microsoft Playwright
- Frontend: Flutter (split-view chat + live agent output)
- Protocol: Protobuf/gRPC

📂 GitHub: https://github.com/TheOnlyBeardedBeast/ogame-agent

This was a great end-to-end build in agent orchestration, tool safety, and reflection-driven autonomy. If I will have some free time I am looking forward to expanding it with stronger planning policies and multi-planet strategy next or extends its capabilities whit ship and deffense building.
