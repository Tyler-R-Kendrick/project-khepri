# Project Khepri Custom Agents

Project Khepri defines repository-level GitHub Copilot custom agents in `.github/agents` and registers their runtime equivalents in `dotnet/src/Modernization/Workflow/GitHubCopilotModernizationAgentRegistry.cs`.

## Implemented Agents

| Agent | Role | Edit access |
| --- | --- | --- |
| `khepri-orchestrator` | Coordinates the workflow and delegates bounded phases. | No |
| `khepri-evolution` | Improves agents, skills, hooks, MCP recommendations, evals, docs, and steering while phase work proceeds. | Yes |
| `khepri-spec` | Extracts or generates requirements, specs, tests, and test plans from legacy and target systems. | Yes |
| `khepri-knowledge` | Models IR, business context, standards, and verification evidence as a queryable knowledge base. | Yes |
| `khepri-planner` | Creates incremental and stage-ready modernization plans. | Yes |
| `khepri-squad-generator` | Generates SDK-first squads, AgentV scenarios, evaluators, test data, rubrics, and live-eval loops. | Yes |
| `khepri-scaffold` | Executes approved scaffolding and minimal type-signature plans. | Yes |
| `khepri-code` | Implements approved behavior with tests first. | Yes |
| `khepri-test` | Runs reproducible verification commands. | No |
| `khepri-modernization-assessor` | Assesses parity, risk, acceptance evidence, and unresolved gaps. | No |
| `app-modernization` | Advises on application modernization patterns. | No |
| `data-modernization` | Advises on data modernization patterns. | No |
| `infra-modernization` | Advises on infrastructure modernization patterns. | No |
| `security-modernization` | Advises on security modernization patterns and regression gates. | No |

Frontmatter correctness and least-privilege tool access are checked by `npm run lint:agents` and `npm run eval:agents`.

## Runtime Source Of Truth

The .NET registry currently:

- creates `CustomAgentConfig` entries for every required Khepri agent;
- sets `khepri-orchestrator` as the default session agent;
- enables subagent streaming;
- loads `.github/skills` and `.copilot/skills`;
- prompts `khepri-knowledge` to discover available knowledge-modeling capabilities and run a query smoke check before handing off retrieval guidance;
- preloads `khepri-modernization-workflow` and `keep-architecture-docs-current` for the orchestrator;
- preloads `keep-architecture-docs-current` for `khepri-evolution`;
- builds Microsoft Agent Framework `AIAgent` wrappers around the GitHub Copilot SDK agents.

```mermaid
flowchart LR
    profiles[".github/agents/*.md"] --> grader["AgentV code-grader"]
    workflow["ModernizationWorkflow.cs"] --> registry["GitHubCopilotModernizationAgentRegistry.cs"]
    skills[".github/skills"] --> registry
    registry --> session["GitHub Copilot SDK SessionConfig"]
    session --> maf["Microsoft Agent Framework AIAgent map"]
    maf --> seq["sequential workflow"]
    maf --> squads["concurrent app/data/infra/security squad workflow"]
```

## Workflow Handoffs

The orchestrator starts `khepri-evolution` first, then delegates the active phase. The implemented high-level order is:

1. Legacy requirements, specs, and regression seed tests.
2. Legacy queryable knowledge-base modeling.
3. Target requirements, specs, and test plans.
4. Target desired-state queryable knowledge-base modeling.
5. Incremental modernization planning.
6. App/data/infra/security pattern guidance.
7. SDK-first squad generation with AgentEvals, evaluators, test data, rubrics, and live-evals.
8. Current-stage plan refinement with knowledge queries.
9. TDD modernization execution, knowledge refinement, and assessment.

```mermaid
sequenceDiagram
    participant orch as khepri-orchestrator
    participant evo as khepri-evolution
    participant phase as Active phase agent
    participant know as khepri-knowledge
    participant gen as khepri-squad-generator
    participant test as khepri-test
    participant assess as khepri-modernization-assessor

    orch->>evo: Start Continuous Evolution
    orch->>phase: Hand off current workflow stage
    phase-->>orch: Return artifacts, evidence, and gaps
    phase->>know: Query or refine knowledge base
    orch->>gen: Generate SDK-first squad and rubric-backed live-evals
    gen->>test: Run focused AgentV, live-evals, and broader validation
    test-->>phase: Return command, exit code, and evidence
    test->>know: Index verification evidence
    orch->>assess: Assess parity, risk, and acceptance readiness
    evo-->>orch: Return approved durable improvements
```

GitHub custom-agent frontmatter uses the official `handoffs` object shape. GitHub.com may not expose every IDE handoff affordance yet, but keeping the frontmatter current preserves compatibility and keeps the contract machine-checkable.

## Skills And Hooks Used By Agents

- `khepri-modernization-workflow`: entrypoint for the .NET workflow source of truth.
- `learn`: captures user corrections into `STEERING.md`.
- `keep-architecture-docs-current`: required for architecture-affecting changes so docs and Mermaid diagrams match implementation.
- `spec-kit`: local Spec Kit and Specify CLI guidance.

Hooks under `.github/hooks` provide deterministic reminders and lightweight capture:

- `learn.json` writes generalized corrections through `learn.mjs`.
- `architecture-docs.json` emits an instruction to invoke `$keep-architecture-docs-current` when prompts indicate architecture-affecting changes.

## Steering

All Khepri agents read `STEERING.md` before phase work. Corrections should be succinct, generalized, and free of secrets or long transcripts. If a correction implies a reusable workflow, `khepri-evolution` should add or update the relevant skill, hook, eval, or instruction.

## Reliable Verification

Agents should treat flaky tests, browser checks, builds, and evals as reliability defects in the verification surface. Prefer deterministic waits for application state, stable selectors, process readiness, isolated databases or ports, and durable assertions over broad retries or fixed sleeps. When a flaky check is fixed, move the reusable learning into shared validation scripts, helpers, skills, hooks, or instructions so future phases inherit the improvement.

## Validation

Run these checks after agent, skill, hook, instruction, eval, or workflow changes:

```powershell
npm run lint:agents
npm run eval:agents:validate
npm run eval:agents
npm run skills:validate
```

Run the .NET workflow tests after changing the workflow contract, registry, or workflow skill behavior:

```powershell
$env:DOTNET_ROLL_FORWARD='Major'; dotnet test dotnet\tests\Code2\NL\Code2NL.Tests.csproj
```
