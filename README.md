### Pillsgood.AdventOfCode

Helpers for solving Advent of Code puzzles from unit tests. It handles:

- Fetching your puzzle input
- Converting input into convenient types
- Submitting/validating your answers

Built for use with NUnit but probably works with other test frameworks too.

### Quick start (NUnit)

1) Add NuGet package `Pillsgood.AdventOfCode` to project.
   - Optionally, add `Pillsgood.AdventOfCode.Login` for interactive login (currently win-x64 only).
2) Add a one-time startup/teardown to your test assembly to initialize the library.

    ```csharp
    [SetUpFixture]
    public sealed class AdventSetup
    {
        private IDisposable? _app;

        [OneTimeSetUp]
        public void Start() => _app = Aoc.Start(cfg =>
        {
            cfg.WithSession("your_session_cookie_here"); // or cfg.WithLogin();
        });

        [OneTimeTearDown]
        public void Stop() => _app?.Dispose();
    }
    ```

3) Create test classes that inherit from `AocFixture`. Use `Input` to read puzzle input and `Answer` to submit/validate.

    ```csharp
    namespace Y2024;

    public class Day01Tests : AocFixture
    {
        [Test]
        public void Part1()
        {
            var numbers = Input.Get<int[]>();
            Answer.Submit(numbers.Sum());
        }
    }
    ```

### Naming conventions

The library detects which puzzle you're solving by inspecting the call stack:

- Year: any `20xx` in the test class' full name (namespace or type name)
- Day: `DayN` / `DayNN` in the test class' full name
- Part: `Part1` or `Part2` in the test method name

If you prefer not to inherit from `AocFixture`, mark your own base class with `[AocFixture]` and resolve
`IPuzzleInputService` / `IAnswerAssertion` from `Locator`.

### Reading input

`Input.Get<T>()` converts the input to `T`: `string`, numbers, anything `IParsable`, and arrays, lists, sets or other
collections of those (one element per line). Extra arguments are passed to the conversions that use them.

```csharp
var text   = Input.Get<string>();
var lines  = Input.Get<List<string>>();
var set    = Input.Get<HashSet<long>>();
var binary = Input.Get<int[]>(NumberStyles.BinaryNumber);
var words  = Input.Get<string[]>(StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
```

Lines are not trimmed unless you pass `StringSplitOptions`.

Custom types can be added with a converter. It's combined with the built-in conversions, so this also enables `Point[]`,
`HashSet<Point>` and so on:

```csharp
cfg.AddInputConverter<string, Point>(Point.Parse);
```

For more control, implement `IInputConverter<TIn, TOut>` (generic converters are supported) and register it the same way.

### Submitting/validating answers

```csharp
Answer.Submit(12345);
await Answer.SubmitAsync("ABCDEF");
```

The answer is submitted if it isn't known yet. Once accepted, it's cached and later runs assert against it instead of
re-submitting.

### Configuration

- `WithSession("<session_cookie>")`: the `session` cookie from `adventofcode.com`
- `WithLogin()` (from `Pillsgood.AdventOfCode.Login`): login window that acquires and caches the session
- `WithSessionProvider(...)`: custom `ISessionProvider`
- `WithCachePath(".aoc-cache.db")`: cache file for inputs, answers and the session (defaults to `store.db`)
- `SetEntryAssembly(...)`: only needed if your tests run from a different assembly than the one calling `Aoc.Start`
- `AddInputConverter(...)`: custom input conversions

An invalid/expired session is cleared and requested again.

### License

See `LICENSE.md`.
