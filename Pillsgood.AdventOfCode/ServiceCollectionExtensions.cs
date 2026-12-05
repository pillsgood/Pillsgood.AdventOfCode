using Microsoft.Extensions.DependencyInjection;
using Pillsgood.AdventOfCode.Common;
using Pillsgood.AdventOfCode.Common.InputConverters;

namespace Pillsgood.AdventOfCode;

internal static class ServiceCollectionExtensions
{
    extension(ServiceCollection services)
    {
        public void AddInputServices()
        {
            services.AddSingleton<IPuzzleInputService, InputService>();
        }

        public void AddAssertionServices()
        {
            services.AddSingleton<IAnswerService, AnswerService>();
            services.AddSingleton<IAnswerAssertion, Assertion>();
        }

        public void AddInputConverters()
        {
            services.AddSingleton<InputConverterService>();

            Type[] builtIns =
            [
                typeof(LinesConverter),
                typeof(ParsableConverter<>),
                typeof(NumberConverter<>),
                typeof(SelectConverter<,>),
                typeof(ArrayConverter<>),
                typeof(ListConverter<>),
                typeof(HashSetConverter<>),
                typeof(ConstructorCollectionConverter<,>),
            ];

            foreach (var type in builtIns)
            {
                services.AddSingleton(new ConverterRegistration(type, null, IsUser: false));
            }
        }
    }
}