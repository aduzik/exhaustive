namespace Exhaustive;

internal static partial class CodeWriterHelpers
{
    extension(CodeWriter writer)
    {
        public void WriteMatcher(UnionTypeContext context)
        {
            const string matchMethod = "Match";
            const string expressionTypeName = "MatchExpression";
            const string configuratorTypeName = "MatchConfigurator";
            const string expressionParam = "matchExpression";
            const string matcherVar = "matcher";
            const string stateParam = "state";
            const string handlerParam = "handler";
            const string predicateParam = "predicate";
            const string unionParam = "union";
            const string valueVar = "value";
            const string unionField = "_union";
            const string hasMatchField = "_hasMatch";
            const string resultField = "_result";

            var stateGeneric = context.StateGeneric;
            var resultGeneric = context.ResultGeneric;

            var statelessDelegateType = $"MatchDelegate<{resultGeneric}>";
            var statefulDelegateType = $"MatchStateDelegate<{stateGeneric}, {resultGeneric}>";
            var expressionType = $"{expressionTypeName}<{resultGeneric}>";
            var configuratorType = $"{configuratorTypeName}<{resultGeneric}>";

            writer.AppendLine($"public delegate void {statelessDelegateType}(ref {expressionType} {expressionParam});");
            writer.AppendLine(
                $"public delegate void {statefulDelegateType}({stateGeneric} {stateParam}, ref {expressionType} {expressionParam});");

            writer.WriteMethod(
                $"public {resultGeneric}",
                $"{matchMethod}<{resultGeneric}>",
                parameters => parameters.WriteParameter(statelessDelegateType, handlerParam),
                writer => writer
                    .AppendLine($"{expressionType} {matcherVar} = new {expressionType}(this);")
                    .AppendLine($"{handlerParam}.Invoke(ref {matcherVar});")
                    .AppendLine()
                    .AppendLine($"return {matcherVar}.GetResult();"));

            writer.WriteMethod(
                $"public {configuratorType}",
                $"{matchMethod}<{resultGeneric}>",
                writeParameters: null,
                writer => writer.AppendLine($"return new {configuratorType}(this);"));

            WriteExpression();
            WriteConfigurator();

            return;

            void WriteExpression()
            {
                using (writer.AppendLine($"public ref struct {expressionType}").BeginBlock())
                {
                    writer
                        .AppendLine($"private readonly {context.UnionType} {unionField};")
                        .AppendLine($"private bool {hasMatchField};")
                        .AppendLine($"private {resultGeneric}? {resultField};")
                        .AppendLine();

                    writer.WriteMethod(
                        "public",
                        expressionTypeName,
                        parameters => parameters.WriteParameter(context.UnionType, unionParam),
                        writer => writer
                            .AppendLine($"this.{unionField} = {unionParam};")
                            .AppendLine($"this.{hasMatchField} = false;")
                            .AppendLine($"this.{resultField} = default;"));

                    foreach (var property in context.Properties)
                    {
                        WriteCaseMethod(property, isConditional: false);
                        WriteCaseMethod(property, isConditional: true);
                    }

                    writer.WriteMethod(
                        "public void",
                        "Default",
                        parameters => parameters.WriteParameter($"global::System.Func<{resultGeneric}>", handlerParam),
                        writer =>
                        {
                            writer.WriteReturnIf(hasMatchField);
                            writer.AppendLine($"{hasMatchField} = true;");
                            writer.AppendLine($"this.{resultField} = {handlerParam}.Invoke();");
                        });

                    writer.WriteMethod(
                        $"public {resultGeneric}",
                        "GetResult",
                        writeParameters: null,
                        writer =>
                        {
                            using (writer.AppendLine($"if (!{hasMatchField})").BeginBlock())
                            {
                                writer.AppendLine("throw new global::System.InvalidOperationException();");
                            }

                            writer.AppendLine($"return {resultField}!;");
                        });
                }
            }

            void WriteCaseMethod(PropertyContext property, bool isConditional)
            {
                writer.WriteMethod(
                    "public void",
                    isConditional ? property.Name + "When" : property.Name,
                    parameters =>
                    {
                        if (isConditional)
                        {
                            parameters.WriteParameter($"global::System.Func<{property.TypeName}, bool>", predicateParam);
                        }

                        parameters.WriteParameter(
                            $"global::System.Func<{property.TypeName}, {resultGeneric}>", handlerParam);
                    },
                    writer =>
                    {
                        using (writer.AppendLine($"if (this.{hasMatchField} ||")
                                   .WriteIndented(indented => indented
                                       .AppendLine($"!this.{unionField}.IsKind({context.GetEnumCase(property)}))"))
                                   .BeginBlock())
                        {
                            writer.AppendLine("return;");
                        }

                        writer.AppendLine($"{property.TypeName} {valueVar} = {unionField}.{property.Name};");

                        if (isConditional)
                        {
                            writer.WriteReturnIf($"!{predicateParam}.Invoke({valueVar})");
                        }

                        writer.AppendLine($"this.{hasMatchField} = true;");
                        writer.AppendLine($"this.{resultField} = {handlerParam}.Invoke({valueVar});");
                    });
            }

            void WriteConfigurator()
            {
                using (writer.AppendLine($"public readonly ref struct {configuratorType}").BeginBlock())
                {
                    writer.AppendLine($"private readonly {context.UnionType} {unionField};");

                    writer.WriteMethod(
                        "public",
                        configuratorTypeName,
                        parameters => parameters.WriteParameter(context.UnionType, unionParam),
                        writer => writer.AppendLine($"this.{unionField} = {unionParam};"));

                    writer.WriteMethod(
                        $"public {resultGeneric}",
                        $"WithState<{stateGeneric}>",
                        parameters =>
                        {
                            parameters.WriteParameter(stateGeneric, stateParam);
                            parameters.WriteParameter(statefulDelegateType, handlerParam);
                        },
                        writer => writer
                            .AppendLine($"{expressionType} {matcherVar} = new {expressionType}(this.{unionField});")
                            .AppendLine($"{handlerParam}.Invoke({stateParam}, ref {matcherVar});")
                            .AppendLine()
                            .AppendLine($"return {matcherVar}.GetResult();"));
                }
            }
        }
    }
}