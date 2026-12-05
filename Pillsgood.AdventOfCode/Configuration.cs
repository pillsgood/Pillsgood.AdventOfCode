using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Pillsgood.AdventOfCode.Common;
using Pillsgood.AdventOfCode.Common.InputConverters;

namespace Pillsgood.AdventOfCode;

public class Configuration
{
    private readonly ServiceCollection _serviceCollection;

    public Configuration(
        ServiceCollection serviceCollection)
    {
        _serviceCollection = serviceCollection;
    }

    public required Assembly EntryAssembly { get; set; }

    public string CachePath { get; set; } = "store.db";

    public Configuration WithSession(string session)
    {
        _serviceCollection.AddSingleton<ISessionProvider>(_ => new StaticSessionProvider(session));
        return this;
    }

    public Configuration WithSessionProvider(Func<ISessionProvider> factory)
    {
        _serviceCollection.AddSingleton<ISessionProvider>(_ => factory());
        return this;
    }

    public Configuration SetEntryAssembly(Assembly assembly)
    {
        EntryAssembly = assembly;
        return this;
    }

    /// <summary>Adds a conversion step that is chained automatically when resolving <c>Input.Get&lt;T&gt;()</c>.</summary>
    public Configuration AddInputConverter<TIn, TOut>(Func<TIn, TOut> convert)
    {
        return AddInputConverter(new DelegateConverter<TIn, TOut>(convert));
    }

    /// <inheritdoc cref="AddInputConverter{TIn,TOut}(Func{TIn,TOut})"/>
    public Configuration AddInputConverter<TIn, TOut>(IInputConverter<TIn, TOut> converter)
    {
        _serviceCollection.AddSingleton(new ConverterRegistration(converter.GetType(), converter, IsUser: true));
        return this;
    }

    /// <summary>
    /// Adds a converter type implementing <see cref="IInputConverter{TIn,TOut}"/>. Open generic definitions
    /// (e.g. <c>typeof(MyConverter&lt;&gt;)</c>) have their type parameters inferred per conversion.
    /// Constructor parameters must be <see cref="IInputConverter{TIn,TOut}"/>s, which are resolved as chains.
    /// </summary>
    public Configuration AddInputConverter(Type converterType)
    {
        if (converterType.IsAbstract || !converterType.GetInterfaces().Any(InputConverterService.IsConverterInterface))
        {
            throw new ArgumentException($"'{converterType}' must be a non-abstract implementation of IInputConverter<TIn, TOut>.", nameof(converterType));
        }

        _serviceCollection.AddSingleton(new ConverterRegistration(converterType, null, IsUser: true));
        return this;
    }

    public Configuration WithCachePath(string path)
    {
        CachePath = path;
        return this;
    }
}