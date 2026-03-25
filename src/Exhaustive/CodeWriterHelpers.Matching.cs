using System.Collections.Immutable;

namespace Exhaustive;

internal static partial class CodeWriterHelpers
{
    extension(CodeWriter writer)
    {
        public void WriteMatcher(UnionTypeContext context)
        {
            const string unionField = "_union";
            const string hasMatchField = "_hasMatch";
            const string resultField = "_result";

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

            writer.AppendLine(
                $"public delegate void {statelessDelegateType}(ref {matcherGenericType} matchExpression);");
            writer.AppendLine(
                $"public delegate void {statefulDelegateType}({stateGeneric} state, ref {matcherGenericType} matchExpression);");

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
                writer.AppendLine($"private readonly {unionTypeName} {unionField};");
                writer.AppendLine($"private bool {hasMatchField};");
                writer.AppendLine($"private {resultGeneric}? {resultField};");

                writer.AppendLine();

                WriteConstructor(writer, unionTypeName);

                foreach (var property in properties)
                {
                    WriteMatchMethods(writer, unionTypeName, property);
                }

                WriteDefaultMethod(writer);
                WriteGetResultMethod(writer);
            }

            using (writer.AppendLine($"public readonly ref struct {configuratorGenericType}")
                       .BeginBlock())
            {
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

            return;

            static void WriteConstructor(CodeWriter writer, string unionTypeName)
            {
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
            }

            static void WriteMatchMethods(CodeWriter writer, string unionTypeName, PropertyContext property)
            {
                const string unionField = "_union";
                const string hasMatchField = "_hasMatch";
                const string resultField = "_result";

                (string kindType, _, _, string kind) = property;
                var matchMethod = kind;
                var conditionalMatchMethod = matchMethod + "When";
                var parameterName = GetParameterName(kind);
                const string predicateParam = "predicate";
                const string handlerParam = "handler";

                WriteMatchMethod(matchMethod, isConditional: false);
                WriteMatchMethod(conditionalMatchMethod, isConditional: true);

                return;

                void WriteMatchMethod(string methodName, bool isConditional)
                {
                    writer.WriteMethod(
                        (kind, parameterName, kindType, unionTypeName, isConditional),
                        $"public void", methodName,
                        writeParameters: static (writer, state) =>
                        {
                            if (state.isConditional)
                            {
                                var predicateType = $"global::System.Func<{state.kindType}, bool>";
                                writer.WriteParameter(predicateType, predicateParam);
                            }

                            var callbackType = $"global::System.Func<{state.kindType}, {resultGeneric}>";
                            writer.WriteParameter(callbackType, handlerParam);
                        },
                        writeBody: static (writer, state) =>
                        {
                            var accessor = $"{unionField}.{state.kind}";
                            const string valueVar = "value";

                            var enumCase = $"{GetEnumName(state.unionTypeName)}.{state.kind}";
                            using (writer.AppendLine($"if (this.{hasMatchField} ||")
                                       .WriteIndented(indented =>
                                       {
                                           indented.AppendLine($"!this.{unionField}.IsKind({enumCase}))");
                                       })
                                       .BeginBlock())
                            {
                                writer.AppendLine("return;");
                            }

                            writer.AppendLine($"{state.kindType} {valueVar} = {accessor};");

                            if (state.isConditional)
                            {
                                using (writer.AppendLine($"if (!{predicateParam}.Invoke({valueVar}))")
                                           .BeginBlock())
                                {
                                    writer.AppendLine("return;");
                                }
                            }

                            writer.AppendLine($"this.{hasMatchField} = true;");
                            writer.AppendLine($"this.{resultField} = {handlerParam}.Invoke({valueVar});");
                        });
                }
            }

            static void WriteDefaultMethod(CodeWriter writer)
            {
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
            }

            static void WriteGetResultMethod(CodeWriter writer)
            {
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
        }
    }
}