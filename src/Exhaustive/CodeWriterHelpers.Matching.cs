using System.Collections.Immutable;

namespace Exhaustive;

internal static partial class CodeWriterHelpers
{
    extension(CodeWriter writer)
    {
        public void WriteMatcher(UnionTypeContext context)
        {
            var unionTypeName = context.TypeName;
            ImmutableList<PropertyContext> properties = context.Properties;

            const string stateGeneric = "TState";
            const string resultGeneric = "T";

            const string statelessDelegateType = $"MatchDelegate<{resultGeneric}>";
            const string statefulDelegateType = $"MatchStateDelegate<{stateGeneric}, {resultGeneric}>";
            const string matcherType = "MatchExpression";
            const string matcherGenericType = matcherType + $"<{resultGeneric}>";
            const string configuratorType = "MatchConfigurator";
            const string configuratorGenericType = configuratorType + $"<{resultGeneric}>";

            writer.AppendLine($"public delegate void {statelessDelegateType}(ref {matcherGenericType} matchExpression);");
            writer.AppendLine($"public delegate void {statefulDelegateType}({stateGeneric} state, ref {matcherGenericType} matchExpression);");

            const string stateParam = "state";
            const string callbackParam = "handler";
            writer.WriteMethod<object?>(
                null,
                $"public {resultGeneric}",
                $"Match<{resultGeneric}>",
                (writer, _) =>
                {
                    writer.WriteParameter(statelessDelegateType, callbackParam);
                }, (writer, _) =>
                {
                    const string matcher = "matcher";

                    writer.AppendLine($"{matcherGenericType} {matcher} = new {matcherGenericType}(this);");
                    writer.AppendLine($"{callbackParam}.Invoke(ref {matcher});").AppendLine();

                    writer.AppendLine($"return {matcher}.GetResult();");
                });

            writer.WriteMethod<object?>(
                null,
                $"public {configuratorGenericType}",
                $"Match<{resultGeneric}>",
                writeParameters: null,
                writeBody: (writer, _) =>
                {
                    writer.AppendLine($"return new {configuratorGenericType}(this);");
                });

            using (writer.AppendLine($"public ref struct {matcherGenericType}")
                       .BeginBlock())
            {
                const string unionField = "_union";
                const string hasMatchField = "_hasMatch";
                const string resultField = "_result";

                writer.AppendLine($"private readonly {unionTypeName} {unionField};");
                writer.AppendLine($"private bool {hasMatchField};");
                writer.AppendLine($"private {resultGeneric}? {resultField};");

                writer.AppendLine();

                writer.WriteMethod((unionTypeName, 0), "public", matcherType,
                    writeParameters: static (writer, state) =>
                    {
                        var parameterName = GetParameterName(state.unionTypeName);
                        writer.WriteParameter(state.unionTypeName, parameterName);
                    },
                    writeBody: static (writer, state) =>
                    {
                        var parameterName = GetParameterName(state.unionTypeName);
                        writer.AppendLine($"this.{unionField} = {parameterName};");
                        writer.AppendLine($"this.{hasMatchField} = false;");
                        writer.AppendLine($"this.{resultField} = default;");
                    });

                foreach ((string kindType, _, _, string kind) in properties)
                {
                    var parameterName = GetParameterName(kind);
                    const string handlerParam = "handler";

                    writer.WriteMethod(
                        (kind, parameterName, kindType, unionTypeName),
                        $"public void", kind,
                        writeParameters: static (writer, state) =>
                        {
                            var callbackType = $"global::System.Func<{state.kindType}, {resultGeneric}>";
                            writer.WriteParameter(callbackType, handlerParam);
                        },
                        writeBody: static (writer, state) =>
                        {
                            var enumCase = $"{GetEnumName(state.unionTypeName)}.{state.kind}";
                            using (writer.AppendLine(
                                           $"if (this.{hasMatchField} || {unionField}.{KindProperty} != {enumCase})")
                                       .BeginBlock())
                            {
                                writer.AppendLine("return;");
                            }

                            var accessor = $"{unionField}.{state.kind}";

                            writer.AppendLine($"this.{hasMatchField} = true;");
                            writer.AppendLine($"this.{resultField} = {handlerParam}.Invoke({accessor});");
                        });
                }

                writer.WriteMethod<object?>(
                    null,
                    $"public void",
                    "Default",
                    writeParameters: (writer, _) =>
                    {
                        const string callbackType = $"global::System.Func<{resultGeneric}>";
                        writer.WriteParameter(callbackType, callbackParam);
                    },
                    writeBody: (writer, _) =>
                    {
                        using (writer.AppendLine($"if ({hasMatchField})")
                                   .BeginBlock())
                        {
                            writer.AppendLine("return;");
                        }

                        writer.AppendLine($"{hasMatchField} = true;");
                        writer.AppendLine($"this.{resultField} = {callbackParam}.Invoke();");
                    });

                writer.WriteMethod<object?>(
                    null,
                    "public T",
                    "GetResult",
                    writeParameters: null,
                    writeBody: (writer, _) =>
                    {
                        using (writer.AppendLine($"if (!{hasMatchField})")
                                   .BeginBlock())
                        {
                            writer.AppendLine("throw new global::System.InvalidOperationException();");
                        }

                        writer.AppendLine($"return {resultField}!;");
                    });
            }

            using (writer.AppendLine($"public readonly ref struct {configuratorGenericType}")
                       .BeginBlock())
            {
                const string unionField = "_union";
                const string unionParam = "union";

                writer.AppendLine($"private readonly {unionTypeName} {unionField};");

                writer.WriteMethod(
                    (unionTypeName, 0), "public",
                    configuratorType,
                    writeParameters: static (writer, state) =>
                    {
                        writer.WriteParameter(state.unionTypeName, unionParam);
                    },
                    writeBody: static (writer, _) =>
                    {
                        writer.AppendLine($"this.{unionField} = {unionParam};");
                    });

                writer.WriteMethod<object?>(
                    null,
                    $"public {resultGeneric}",
                    $"WithState<{stateGeneric}>",
                    writeParameters: (writer, _) =>
                    {
                        writer.WriteParameter(stateGeneric, stateParam);
                        writer.WriteParameter(statefulDelegateType, callbackParam);
                    },
                    writeBody: (writer, _) =>
                    {
                        const string matcher = "matcher";
                        writer.AppendLine(
                            $"{matcherGenericType} {matcher} = new {matcherGenericType}(this.{unionField});");
                        writer.AppendLine($"{callbackParam}.Invoke({stateParam}, ref {matcher});").AppendLine();

                        writer.AppendLine($"return {matcher}.GetResult();");
                    });
            }
        }
    }
}