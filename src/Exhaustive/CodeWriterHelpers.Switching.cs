namespace Exhaustive;

internal static partial class CodeWriterHelpers
{
    extension(CodeWriter writer)
    {
        public void WriteSwitcher(UnionTypeContext context)
        {
            const string switchMethod = "Switch";
            const string expressionType = "SwitchExpression";
            const string configuratorType = "SwitchConfigurator";
            const string statelessDelegateType = "SwitchDelegate";
            const string expressionParam = "switchExpression";
            const string switcherVar = "switcher";
            const string configuratorVar = "configurator";
            const string stateParam = "state";
            const string handlerParam = "handler";
            const string predicateParam = "when";
            const string unionParam = "union";
            const string valueVar = "value";
            const string unionField = "_union";
            const string hasResultField = "_hasResult";

            var stateGeneric = context.StateGeneric;
            var statefulDelegateType = $"SwitchDelegate<{stateGeneric}>";

            writer.AppendLine($"public delegate void {statelessDelegateType}(ref {expressionType} {expressionParam});");
            writer.AppendLine(
                $"public delegate void {statefulDelegateType}({stateGeneric} {stateParam}, ref {expressionType} {expressionParam});");

            writer.WriteMethod(
                "public void",
                switchMethod,
                parameters => parameters.WriteParameter(statelessDelegateType, handlerParam),
                writer => writer
                    .AppendLine($"{expressionType} {switcherVar} = new {expressionType}(this);")
                    .AppendLine($"{handlerParam}.Invoke(ref {switcherVar});"));

            using (writer.AppendLine($"public {configuratorType} {switchMethod}()").BeginBlock())
            {
                writer
                    .AppendLine($"{configuratorType} {configuratorVar} = new {configuratorType}(this);")
                    .AppendLine($"return {configuratorVar};");
            }

            WriteExpression();
            WriteConfigurator();

            return;

            void WriteExpression()
            {
                using (writer.AppendLine($"public ref struct {expressionType}").BeginBlock())
                {
                    writer.AppendLine($"private readonly {context.UnionType} {unionField};");
                    writer.AppendLine($"private bool {hasResultField};");

                    writer.WriteMethod(
                        "public",
                        expressionType,
                        parameters => parameters.WriteParameter(context.UnionType, unionParam),
                        writer => writer
                            .AppendLine($"this.{unionField} = {unionParam};")
                            .AppendLine($"this.{hasResultField} = false;"));

                    foreach (var property in context.Properties)
                    {
                        WriteCaseMethod(property, isConditional: false);
                        WriteCaseMethod(property, isConditional: true);
                    }

                    writer.WriteMethod(
                        "public void",
                        "Default",
                        parameters => parameters.WriteParameter("global::System.Action", handlerParam),
                        writer =>
                        {
                            writer.WriteReturnIf($"this.{hasResultField}");
                            writer.AppendLine($"{handlerParam}.Invoke();");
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

                        parameters.WriteParameter($"global::System.Action<{property.TypeName}>", handlerParam);
                    },
                    writer =>
                    {
                        writer.WriteReturnIf(
                            $"this.{hasResultField} || !this.{unionField}.IsKind({context.GetEnumCase(property)})");

                        writer.AppendLine($"{property.TypeName} {valueVar} = this.{unionField}.{property.Name};");

                        if (isConditional)
                        {
                            writer.WriteReturnIf($"!{predicateParam}.Invoke({valueVar})");
                        }

                        writer.AppendLine($"this.{hasResultField} = true;");
                        writer.AppendLine($"{handlerParam}.Invoke({valueVar});");
                    });
            }

            void WriteConfigurator()
            {
                using (writer.AppendLine($"public ref struct {configuratorType}").BeginBlock())
                {
                    writer.WriteMethod(
                        "public",
                        configuratorType,
                        parameters => parameters.WriteParameter(context.UnionType, unionParam),
                        writer => writer.AppendLine($"this.{unionField} = {unionParam};"));

                    writer.AppendLine($"private readonly {context.UnionType} {unionField};");

                    writer.WriteMethod(
                        "public void",
                        $"WithState<{stateGeneric}>",
                        parameters =>
                        {
                            parameters.WriteParameter(stateGeneric, stateParam);
                            parameters.WriteParameter(statefulDelegateType, handlerParam);
                        },
                        writer => writer
                            .AppendLine($"{expressionType} {switcherVar} = new {expressionType}(this.{unionField});")
                            .AppendLine($"{handlerParam}.Invoke({stateParam}, ref {switcherVar});"));
                }
            }
        }
    }
}