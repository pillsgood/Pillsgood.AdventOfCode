using System.Collections.Concurrent;
using System.Reflection;
using Pillsgood.AdventOfCode.Common.InputConverters;

namespace Pillsgood.AdventOfCode.Common;

internal sealed record ConverterRegistration(Type Type, object? Instance, bool IsUser);

internal sealed class InputConverterService
{
    private const int MaxCost = 8;

    private readonly Edge[] _edges;
    private readonly ConcurrentDictionary<(Type Target, string Arguments), Func<object?, InputArguments, object?>> _cache = new();

    public InputConverterService(IEnumerable<ConverterRegistration> registrations)
    {
        _edges = [.. registrations.SelectMany((registration, id) => Edge.From(registration, id))];
    }

    public T Convert<T>(string input, InputArguments arguments)
    {
        var invoke = _cache.GetOrAdd((typeof(T), arguments.TypeKey),
            _ => new Resolver(_edges, arguments).Resolve(typeof(string), typeof(T)).Invoke);
        return (T)invoke(input.TrimEnd('\r', '\n'), arguments)!;
    }

    private sealed class Edge(int id, Type type, object? instance, Type @in, Type @out, bool isUser)
    {
        public int Id { get; } = id;

        public Type Type { get; } = type;
        public object? Instance { get; } = instance;
        public Type In { get; } = @in;
        public Type Out { get; } = @out;
        public bool IsUser { get; } = isUser;
        public Type[] Parameters { get; } = type.IsGenericTypeDefinition ? type.GetGenericArguments() : [];

        public static IEnumerable<Edge> From(ConverterRegistration registration, int id)
        {
            var type = registration.Instance?.GetType() ?? registration.Type;
            return type.GetInterfaces()
                .Where(IsConverterInterface)
                .Select(i => i.GetGenericArguments())
                .Select(args => new Edge(id, type, registration.Instance, args[0], args[1], registration.IsUser));
        }
    }

    internal static bool IsConverterInterface(Type type)
    {
        return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IInputConverter<,>);
    }

    private sealed record Plan(int Cost, int Affinity, int UserCount, string Key, string Description, Func<object?, InputArguments, object?> Invoke)
    {
        public static readonly Plan Identity = new(0, 0, 0, "", "", static (x, _) => x);

        public Plan Then(Plan next)
        {
            var description = Description.Length == 0 ? next.Description : $"{Description} -> {next.Description}";
            var first = Invoke;
            var second = next.Invoke;
            return new Plan(Cost + next.Cost, Affinity + next.Affinity, UserCount + next.UserCount, $"{Key}|{next.Key}", description,
                (x, args) => second(first(x, args), args));
        }
    }

    private sealed class Resolver
    {
        private readonly Edge[] _edges;
        private readonly InputArguments _arguments;
        private readonly Dictionary<(Type, Type), Plan?> _best = new();
        private readonly HashSet<(Type, Type)> _inProgress = [];
        private readonly Dictionary<(Type, Type, int), List<Plan>> _search = new();
        private readonly Dictionary<(Type, int), List<Type>> _forward = new();
        private readonly Dictionary<(Edge, Type), Plan?> _blocks = new();

        public Resolver(Edge[] edges, InputArguments arguments)
        {
            _edges = edges;
            _arguments = arguments;
        }

        public Plan Resolve(Type source, Type goal)
        {
            return FindBest(source, goal) ?? throw new InvalidOperationException(
                $"No conversion from '{Name(source)}' to '{Name(goal)}' within {MaxCost} steps. " +
                $"Register a converter with cfg.AddInputConverter(...).");
        }

        private Plan? FindBest(Type source, Type goal)
        {
            var key = (source, goal);
            if (_best.TryGetValue(key, out var cached)) return cached;
            if (!_inProgress.Add(key)) return null;

            Plan? best = null;
            try
            {
                for (var budget = 0; budget <= MaxCost && best is null; budget++)
                {
                    var plans = Search(source, goal, budget);
                    if (plans.Count > 0) best = SelectBest(plans, source, goal);
                }
            }
            finally
            {
                _inProgress.Remove(key);
            }

            _best[key] = best;
            return best;
        }

        private static Plan SelectBest(List<Plan> plans, Type source, Type goal)
        {
            var minCost = plans.Min(p => p.Cost);
            var ranked = plans
                .Where(p => p.Cost == minCost)
                .OrderByDescending(p => p.Affinity)
                .ThenByDescending(p => p.UserCount)
                .ToList();

            var best = ranked[0];
            var tied = ranked.Where(p => p.Affinity == best.Affinity && p.UserCount == best.UserCount).ToList();
            if (tied.Count == 1) return best;

            throw new InvalidOperationException(
                $"Ambiguous conversion from '{Name(source)}' to '{Name(goal)}'. Candidates:{Environment.NewLine}" +
                string.Join(Environment.NewLine, tied.Select(p => $"  {p.Description}")) + Environment.NewLine +
                "Register a more direct converter or adjust GetAffinity to disambiguate.");
        }

        private List<Plan> Search(Type source, Type goal, int budget)
        {
            var key = (source, goal, budget);
            if (_search.TryGetValue(key, out var cached)) return cached;

            var plans = new List<Plan>();
            if (goal.IsAssignableFrom(source)) plans.Add(Plan.Identity);

            if (budget > 0)
            {
                foreach (var edge in _edges)
                foreach (var outBindings in OutputBindings(edge, goal))
                foreach (var bindings in InputBindings(edge, outBindings, source, budget - 1))
                {
                    if (Instantiate(edge, bindings) is not { } block || block.Cost > budget) continue;

                    var input = Substitute(edge.In, bindings);
                    plans.AddRange(Search(source, input, budget - block.Cost).Select(previous => previous.Then(block)));
                }
            }

            plans = [.. plans.DistinctBy(p => p.Key)];
            _search[key] = plans;
            return plans;
        }

        private static IEnumerable<Dictionary<Type, Type>> OutputBindings(Edge edge, Type goal)
        {
            if (!edge.Out.ContainsGenericParameters)
            {
                if (goal.IsAssignableFrom(edge.Out)) yield return [];
                yield break;
            }

            foreach (var super in Supertypes(edge.Out))
            {
                var bindings = new Dictionary<Type, Type>();
                if (Unify(super, goal, bindings) && Propagate(edge, bindings)) yield return bindings;
            }
        }

        private IEnumerable<Dictionary<Type, Type>> InputBindings(Edge edge, Dictionary<Type, Type> bindings, Type source, int budget)
        {
            var input = Substitute(edge.In, bindings);
            if (!input.ContainsGenericParameters)
            {
                yield return bindings;
                yield break;
            }

            foreach (var reachable in Forward(source, budget))
            foreach (var bound in InputMatches(edge, input, reachable, bindings))
            {
                yield return bound;
            }
        }

        private static IEnumerable<Dictionary<Type, Type>> InputMatches(Edge edge, Type input, Type type, Dictionary<Type, Type> bindings)
        {
            if (!input.ContainsGenericParameters)
            {
                if (input.IsAssignableFrom(type)) yield return bindings;
                yield break;
            }

            // A bare type parameter binds to the exact type rather than to every one of its supertypes.
            var candidates = input.IsGenericParameter ? [type] : Supertypes(type);
            foreach (var candidate in candidates)
            {
                var bound = new Dictionary<Type, Type>(bindings);
                if (Unify(input, candidate, bound) && Propagate(edge, bound)) yield return bound;
            }
        }

        private List<Type> Forward(Type source, int budget)
        {
            var key = (source, budget);
            if (_forward.TryGetValue(key, out var cached)) return cached;

            var result = new List<Type> { source };
            var seen = new HashSet<Type> { source };
            var frontier = result.ToList();
            for (var step = 0; step < budget && frontier.Count > 0; step++)
            {
                var next = new List<Type>();
                foreach (var type in frontier)
                foreach (var edge in _edges)
                foreach (var bindings in InputMatches(edge, edge.In, type, []))
                {
                    var output = Substitute(edge.Out, bindings);
                    if (output.ContainsGenericParameters || Close(edge, bindings) is null) continue;
                    if (seen.Add(output)) next.Add(output);
                }

                result.AddRange(next);
                frontier = next;
            }

            _forward[key] = result;
            return result;
        }

        private Plan? Instantiate(Edge edge, Dictionary<Type, Type> bindings)
        {
            if (Close(edge, bindings) is not { } type) return null;

            var key = (edge, type);
            if (_blocks.TryGetValue(key, out var cached)) return cached;

            var plan = CreateBlock(edge, type, bindings);
            _blocks[key] = plan;
            return plan;
        }

        private Plan? CreateBlock(Edge edge, Type type, Dictionary<Type, Type> bindings)
        {
            var cost = 1;
            var affinity = 0;
            var userCount = edge.IsUser ? 1 : 0;
            var description = Name(type);
            var instance = edge.Instance;
            var dependencyKeys = new List<string>();

            if (instance is null)
            {
                if (type.IsAbstract) return null;
                var constructor = type.GetConstructors().MaxBy(c => c.GetParameters().Length);
                if (constructor is null) return null;

                var dependencies = new List<object>();
                var dependencyNames = new List<string>();
                foreach (var parameter in constructor.GetParameters())
                {
                    if (!IsConverterInterface(parameter.ParameterType)) return null;

                    var types = parameter.ParameterType.GetGenericArguments();
                    if (FindBest(types[0], types[1]) is not { } dependency) return null;

                    dependencies.Add(Activator.CreateInstance(typeof(ChainConverter<,>).MakeGenericType(types), dependency.Invoke)!);
                    dependencyKeys.Add(dependency.Key);
                    dependencyNames.Add(dependency.Description.Length == 0 ? "identity" : dependency.Description);
                    cost += dependency.Cost;
                    affinity += dependency.Affinity;
                    userCount += dependency.UserCount;
                }

                instance = constructor.Invoke([.. dependencies]);
                if (dependencyNames.Count > 0) description += $"({string.Join(", ", dependencyNames)})";
            }

            var bind = _bindMethod.MakeGenericMethod(Substitute(edge.In, bindings), Substitute(edge.Out, bindings));
            var (invoke, ownAffinity) = ((Func<object?, InputArguments, object?>, int))bind.Invoke(null, [instance, _arguments])!;
            if (ownAffinity < 0) return null;

            var key = $"{edge.Id}:{type.FullName}({string.Join(",", dependencyKeys)})";
            return new Plan(cost, affinity + ownAffinity, userCount, key, description, invoke);
        }

        private static readonly MethodInfo _bindMethod = typeof(Resolver).GetMethod(nameof(Bind), BindingFlags.NonPublic | BindingFlags.Static)!;

        private static (Func<object?, InputArguments, object?>, int) Bind<TIn, TOut>(object instance, InputArguments arguments)
        {
            var converter = (IInputConverter<TIn, TOut>)instance;
            return ((x, args) => converter.Convert((TIn)x!, args), converter.GetAffinity(arguments));
        }

        private static Type? Close(Edge edge, Dictionary<Type, Type> bindings)
        {
            if (edge.Parameters.Length == 0) return edge.Type;
            if (!edge.Parameters.All(bindings.ContainsKey)) return null;

            try
            {
                return edge.Type.MakeGenericType([.. edge.Parameters.Select(p => bindings[p])]);
            }
            catch (ArgumentException)
            {
                return null; // generic constraint violated
            }
        }
    }

    private static bool Propagate(Edge edge, Dictionary<Type, Type> bindings)
    {
        bool changed;
        do
        {
            changed = false;
            foreach (var parameter in edge.Parameters)
            {
                if (!bindings.TryGetValue(parameter, out var bound)) continue;

                foreach (var constraint in parameter.GetGenericParameterConstraints().Where(c => c.ContainsGenericParameters))
                {
                    var match = Supertypes(bound)
                        .Select(super => (super, attempt: new Dictionary<Type, Type>(bindings)))
                        .FirstOrDefault(x => Unify(constraint, x.super, x.attempt));
                    if (match.attempt is null) return false;

                    if (match.attempt.Count == bindings.Count) continue;
                    foreach (var (key, value) in match.attempt) bindings[key] = value;
                    changed = true;
                }
            }
        } while (changed);

        return true;
    }

    private static bool Unify(Type pattern, Type type, Dictionary<Type, Type> bindings)
    {
        if (pattern.IsGenericParameter)
        {
            if (bindings.TryGetValue(pattern, out var bound)) return bound == type;
            if (type.ContainsGenericParameters) return false;
            bindings[pattern] = type;
            return true;
        }

        if (!pattern.ContainsGenericParameters) return pattern == type;

        if (pattern.IsArray)
        {
            return type.IsArray && pattern.IsSZArray == type.IsSZArray && pattern.GetArrayRank() == type.GetArrayRank()
                   && Unify(pattern.GetElementType()!, type.GetElementType()!, bindings);
        }

        if (!pattern.IsGenericType || !type.IsGenericType || pattern.GetGenericTypeDefinition() != type.GetGenericTypeDefinition())
        {
            return false;
        }

        var patternArgs = pattern.GetGenericArguments();
        var typeArgs = type.GetGenericArguments();
        for (var i = 0; i < patternArgs.Length; i++)
        {
            if (!Unify(patternArgs[i], typeArgs[i], bindings)) return false;
        }

        return true;
    }

    private static Type Substitute(Type pattern, Dictionary<Type, Type> bindings)
    {
        if (pattern.IsGenericParameter) return bindings.GetValueOrDefault(pattern, pattern);
        if (!pattern.ContainsGenericParameters) return pattern;

        if (pattern.IsArray)
        {
            var element = Substitute(pattern.GetElementType()!, bindings);
            return pattern.IsSZArray ? element.MakeArrayType() : element.MakeArrayType(pattern.GetArrayRank());
        }

        return pattern.GetGenericTypeDefinition().MakeGenericType([.. pattern.GetGenericArguments().Select(a => Substitute(a, bindings))]);
    }

    private static readonly Type[] _arrayInterfaces =
        [typeof(IEnumerable<>), typeof(ICollection<>), typeof(IList<>), typeof(IReadOnlyCollection<>), typeof(IReadOnlyList<>)];

    private static IEnumerable<Type> Supertypes(Type type)
    {
        yield return type;
        if (type.IsGenericParameter) yield break;

        if (type.IsSZArray)
        {
            foreach (var definition in _arrayInterfaces) yield return definition.MakeGenericType(type.GetElementType()!);
            yield return typeof(Array);
            yield return typeof(object);
            yield break;
        }

        for (var current = type.BaseType; current is not null; current = current.BaseType) yield return current;
        foreach (var @interface in type.GetInterfaces()) yield return @interface;
    }

    private static string Name(Type type)
    {
        if (type.IsArray) return $"{Name(type.GetElementType()!)}[]";
        if (!type.IsGenericType) return type.Name;
        var name = type.Name[..type.Name.IndexOf('`')];
        return $"{name}<{string.Join(", ", type.GetGenericArguments().Select(Name))}>";
    }
}