# ProjectName

## Documentation

Anvil (https://anvil.st0o0.net) is binding for all C# in this repository. It is a requirement, not background reading.

- Index of pages: https://anvil.st0o0.net/llms.txt (full text: https://anvil.st0o0.net/llms-full.txt)
- Look conventions and library docs up with the `snotra` MCP tools (`search_docs`, `read_page`, `list_pages`) before fetching URLs; the sources are listed in `.snotra.json`.
- Look up Akka.NET APIs and docs with the `akr` MCP tools (local tool, `dotnet tool restore`; registered in `.mcp.json`) before guessing a signature or reading decompiled code.
- Read the matching Anvil page before writing or changing code in an area. If the `anvil` Claude Code plugin is installed it hands the page over on the first edit per topic; otherwise read it yourself.
- When delegating C# work to a subagent, state in the prompt that Anvil is binding.
- Terp / Terp.Akka are the foundation library: use them before hand-rolling hosting, actor registration, actor lookup or backoff. Rules: https://anvil.st0o0.net/terp/usage, API index: https://terp.noneedconcept.org/llms.txt

Rules further down in this file override Anvil where they conflict.

## Hard rules

These rules are binding and repeat the most-violated parts of Anvil. They are not the whole of Anvil: read the matching page (snotra `read_page`) before working in an area.

### Always

- Every new enum starts with `Unknown = 0`; every member of a persistence enum has an explicit `int` value that is never changed, reused or reordered.
- Convert between enum types only with an exhaustive `switch` expression whose `_ => throw new ArgumentOutOfRangeException(...)` arm covers `Unknown`; never `(Target)(int)source`.
- Never use `string` for a value from a known finite set and never call `.ToString()` on an enum in a response.
- Never modify `.editorconfig` (no custom style or naming rules, no severity changes), add `<NoWarn>` or `#pragma warning disable`; fix the code. The build stays at 0 warnings; run `dotnet format` after editing `.cs` files.
- Add and remove packages only with `dotnet add package` / `dotnet remove package`, never by editing `.csproj` or `Directory.Packages.props` by hand.
- No `async void`, `.Result` or `.Wait()`; pass a `CancellationToken` through wherever the signature allows one; inject `TimeProvider`, never read `DateTime.Now` / `DateTime.UtcNow`.
- Tests assert the exact value (never only "not null" or "did not throw"), never use `Thread.Sleep` / `Task.Delay`, and pass `TestContext.Current.CancellationToken`.

Details: `/csharp/coding-standards/`, `/csharp/async-patterns/`, `/csharp/type-design/`, `/csharp/enum-conventions/`, `/testing/philosophy/`, `/testing/assertions/`, `/getting-started/project-scaffolding/`.

### Akka.NET

- Domain state lives in its own `sealed class <Actor>State` (never as fields on the actor), mutated only through `Apply(...)` overloads; reply with `GetSnapshot()`, never the state object.
- Never pass `IActorRef` as a constructor parameter; resolve actors with `Context.GetActor<TMarker>()` or `IActorRegistry`, and create actors with DI dependencies via `resolver.Props<T>()` (children: `Context.ResolveChildActor<T>(name)`).
- Use `PipeTo(Self, success:, failure:)` with a project-owned `XxxFailed(Exception Cause)` record; never `ContinueWith`.
- Akka.Streams: check the built-in stages first (for asking an actor the `.Ask<T>(actor, timeout)` stage); write a custom `GraphStage` or `SelectAsync` + `actor.Ask` only when no built-in stage does the job.
- Akka.Streams: stage lambdas use only their parameters and injected services; never close over actor fields, `Context`, `Sender` or other mutable state. A stream continues after a failing element only via Terp's `.ResumeOnError(log)`; never a silent resume strategy.
- Persistence: snapshot only `_state.GetPersistenceState()` at an interval (`LastSequenceNr % SnapshotInterval == 0`), never unconditionally; persistence DTOs are extend-only records. Never call `Persist`/`PersistAll` inside a `DeferAsync` callback: the events are written, but commands are no longer stashed and the actor stops processing commands afterwards.
- A backoff supervisor is optional; if a persistent actor is wrapped, use `BackoffOnStop`, never `BackoffOnFailure`; shard and region entities are never wrapped.
- Actors log with `ILoggingAdapter` (`Context.GetLogger()`), never `ILogger`; test actors with `TestProbe`s and never mock actors.

Details: `/akka/actor-design/`, `/akka/state-management/`, `/akka/messaging/`, `/akka/persistence/`, `/akka/streams/`, `/akka/supervision/`, `/akka/cluster/`, `/testing/actor-testing/`, `/observability/logging/`.

### API

- One static `{Feature}ApiEndpoints` class per feature with one `Map{Feature}Api(this WebApplication app)` method; the group root route is `"/"`, never `""`.
- Endpoint handlers are inline lambdas; `private static` handler methods and method group references (`MapGet("/", HandleList)`) are prohibited.
- A handler resolves the actor from `IActorRegistry`, asks it, and switches on the response to an `IResult`; no business logic in the lambda.
- API request/response records are separate from domain messages and mapped only through `ToApi()` / `ToMessage()` / `ToCommand()` extensions.
- API enums serialize as integers: no global `JsonStringEnumConverter`; handlers reject `Unknown` before mapping.
- Options: `AddOptions<T>().Bind(section).ValidateOnStart()` with a dedicated `IValidateOptions<T>` class, not an inline `.Validate(...)` lambda; never register `new MyOptions(...)` as a singleton.

Details: `/api/minimal-api/`, `/api/models-and-mapping/`, `/config/options-pattern/`, `/config/dependency-injection/`.

### Terp

- Use Terp before hand-rolling hosting, actor registration, actor lookup or backoff; check `https://terp.noneedconcept.org/llms.txt` before adding a helper.
- Configure the host with one `XxxSetup : ISetup<TTarget>` per concern, listed explicitly via `builder.Setups().Add<T>()` / `app.Setups().Add<T>()`; no registrations dumped in `Program.cs`.
- One actor system per host: a single class deriving from `ActorSystemSetup`; libraries declare actors with `IActorRegistration` (`services.AddActorRegistration<T>()`), applied with `builder.ApplyRegistrations(serviceProvider)` in `BuildSystem`.
- Find actors with `Context.GetActor<TMarker>()`, create them with `ResolveActor<T>()` / `Context.ResolveChildActor<T>(name)`; for per-entity actors use `WithEntityRegion<TKey>` with `IWithEntityId`, not a custom child-per-entity parent.
- Servus and Servus.Akka are retired: never add them to a project.

Details: `/terp/usage/`.

## Quality gates

### Slopwatch (LLM anti-cheat)

Every code change is validated by Slopwatch via Claude Code hook (`.claude/settings.json`).
Strict mode comes from the command line, not from a config file: the hook and CI fail on warnings as well as errors.
Manual run from the repo root: `dotnet tool restore`, then `dotnet slopwatch analyze -d . --fail-on warning`.

- Never disable tests (`Skip=`, `Ignore`, `#if false`)
- Never suppress warnings (`#pragma warning disable`, `SuppressMessage`, `<NoWarn>`)
- Never add empty catch blocks
- Never add `Task.Delay` / `Thread.Sleep` in tests
- Never bypass CPM with inline `Version` attributes

If Slopwatch flags something, fix the underlying issue. Do not update the baseline unless there is a documented, justified reason.

### Architecture tests

ArchUnitNET enforces project reference direction and domain isolation. See `ProjectName.Architecture.Tests`.

## Plugin Skills — application-specific

These skills are most relevant for service/API/Akka.NET projects:

### ASP.NET Core & Blazor

- Minimal API endpoints → `dotnet-aspnetcore:dotnet-webapi`
- Blazor components → `dotnet-blazor:author-component`, `dotnet-blazor:coordinate-components`
- Blazor auth → `dotnet-blazor:configure-auth`
- JS interop → `dotnet-blazor:use-js-interop`
- Prerendering → `dotnet-blazor:support-prerendering`
- Data-driven scaffolding → `dotnet-data:create-datadriven-aspnetcore`
- EF Core query optimization → `dotnet-data:optimizing-ef-core-queries`

### Akka.NET

- Best practices → `dotnet-skills:akka-best-practices`
- Hosting & actor patterns → `dotnet-skills:akka-hosting-actor-patterns`
- Aspire integration → `dotnet-skills:akka-aspire-configuration`
- Management & discovery → `dotnet-skills:akka-management`
- Testing actors → `dotnet-skills:akka-testing-patterns`
- Architecture agent → `dotnet-skills:akka-net-specialist`

### Aspire

- AppHost config → `dotnet-skills:aspire-configuration`
- Service defaults → `dotnet-skills:aspire-service-defaults`
- Integration testing → `dotnet-skills:aspire-integration-testing`
- Email testing → `dotnet-skills:aspire-mailpit-integration`

### Container Publishing

- SDK container builds → `dotnet-skills:sdk-container-publishing`

## Project conventions

- Central Package Management — versions in `Directory.Packages.props`, never inline
- `TreatWarningsAsErrors` is on — fix warnings, don't suppress them
- `.editorconfig` defines style — never modify it to silence warnings
- Conventional Commits enforced by commitlint
- Single-line commit messages, no body
