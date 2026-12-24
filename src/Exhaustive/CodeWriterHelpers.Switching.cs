using System.Collections.Immutable;

namespace Exhaustive;

internal static partial class CodeWriterHelpers
{

    extension(CodeWriter writer)
    {
        public CodeWriter WriteSwitcher(UnionTypeContext context)
        {
            var stateGeneric = context.StateGeneric;
            const string switchMethod = "Switch";
            const string switcherType = "SwitchExpression";
            const string configuratorType = "SwitchConfigurator";
            const string statelessSwitcherDelegate = "SwitchDelegate";
            var statefulSwitcherDelegate = $"SwitchDelegate<{stateGeneric}>";
            const string defaultCallbackDelegate = "global::System.Action";
            const string switchExpressionParam = "switchExpression";
            const string stateParam = "state";
            const string callbackParam = "handler";
            const string unionField = "_union";

            var unionType = context.TypeName;
            ImmutableList<PropertyContext> properties = context.Properties;

            writer.AppendLine($"public delegate void {statelessSwitcherDelegate}(ref {switcherType} {switchExpressionParam});");
            writer.AppendLine($"public delegate void {statefulSwitcherDelegate}({stateGeneric} state, ref {switcherType} switchExpression);");

            WriteStatelessSwitchMethod(writer);
            WriteStatefulSwitchMethod(writer);

            using (writer.AppendLine($"public ref struct {switcherType}")
                       .BeginBlock())
            {
                const string hasResultField = "_hasResult";

                writer.AppendLine($"private readonly {context.UnionType} {unionField};");
                writer.AppendLine($"private bool {hasResultField};");

                WriteConstructor(writer, context);

                foreach (var property in properties)
                {
                    WriteSwitchMethods(writer, context, property);
                }

                WriteDefaultMethod(writer);

                static void WriteConstructor(CodeWriter writer, UnionTypeContext context)
                {
                    const string unionParam = "union";
                    writer.WriteMethod(
                        context,
                        "public",
                        switcherType,
                        writeParameters: static (writer, state) =>
                        {
                            writer.WriteParameter(state.UnionType, unionParam);
                        },
                        writeBody: static (writer, _) =>
                        {
                            writer.AppendLine($"this.{unionField} = {unionParam};");
                            writer.AppendLine($"this.{hasResultField} = false;");
                        });
                }

                static void WriteSwitchMethods(CodeWriter writer, UnionTypeContext context, PropertyContext property)
                {
                    var unconditionalMethodName = property.Name;
                    var conditionalMethodName = unconditionalMethodName + "When";

                    WriteSwitchMethod(context, unconditionalMethodName, property.TypeName, property.Name, isConditional: false);
                    WriteSwitchMethod(context, conditionalMethodName, property.TypeName, property.Name, isConditional: true);

                    return;

                    void WriteSwitchMethod(UnionTypeContext context, string methodName, string kindType, string kind, bool isConditional)
                    {
                        const string predicateParam = "when";
                        const string handlerParam = "handler";

                        writer.WriteMethod(
                            (context, isConditional, kind, kindType),
                            "public void",
                            methodName,
                            writeParameters: static (writer, state) =>
                            {
                                var handlerDelegate = $"global::System.Action<{state.kindType}>";
                                var predicateDelegate = $"global::System.Func<{state.kindType}, bool>";

                                if (state.isConditional)
                                {
                                    writer.WriteParameter(predicateDelegate, predicateParam);
                                }

                                writer.WriteParameter(handlerDelegate, handlerParam);
                            },
                            writeBody: static (writer, state) =>
                            {
                                var kindEnumCase = $"{state.context.EnumType}.{state.kind}";
                                using (writer.AppendLine(
                                               $"if (this.{hasResultField} || !this.{unionField}.IsKind({kindEnumCase}))")
                                           .BeginBlock())
                                {
                                    writer.AppendLine("return;");
                                }

                                const string valueVar = "value";

                                writer.AppendLine($"{state.kindType} {valueVar} = this.{unionField}.{state.kind};");

                                if (state.isConditional)
                                {
                                    using (writer.AppendLine($"if (!{predicateParam}.Invoke({valueVar}))")
                                               .BeginBlock())
                                    {
                                        writer.AppendLine("return;");
                                    }
                                }

                                writer.AppendLine($"this.{hasResultField} = true;");
                                writer.AppendLine($"{handlerParam}.Invoke({valueVar});");
                            });
                    }
                }

                static void WriteDefaultMethod(CodeWriter writer)
                {
                    writer.WriteMethod<object?>(null,
                        "public void",
                        "Default",
                        writeParameters: static (writer, state) =>
                        {
                            writer.WriteParameter(defaultCallbackDelegate, callbackParam);
                        },
                        writeBody: static (writer, state) =>
                        {
                            using (writer.AppendLine($"if (this.{hasResultField})")
                                       .BeginBlock())
                            {
                                writer.AppendLine("return;");
                            }

                            writer.AppendLine($"{callbackParam}.Invoke();");
                        });
                }
            }

            using (writer.AppendLine($"public ref struct {configuratorType}")
                       .BeginBlock())
            {
                const string unionParam = "union";

                WriteConstructor(writer, context);
                writer.AppendLine($"private readonly {context.UnionType} {unionField};");
                WriteWithStateMethod(writer, stateGeneric, statefulSwitcherDelegate);

                static void WriteConstructor(CodeWriter writer, UnionTypeContext context)
                {
                    writer.WriteMethod(
                        (context, 0),
                        "public",
                        configuratorType,
                        writeParameters: static (writer, state) =>
                        {
                            writer.WriteParameter(state.context.UnionType, unionParam);
                        },
                        writeBody: static (writer, _) =>
                        {
                            writer.AppendLine($"this.{unionField} = {unionParam};");
                        }
                    );

                }

                static void WriteWithStateMethod(CodeWriter writer, string stateGeneric, string statefulSwitcherDelegate)
                {
                    writer.WriteMethod<object?>(
                        null,
                        "public void",
                        $"WithState<{stateGeneric}>",
                        writeParameters: (writer, _) =>
                        {
                            writer.WriteParameter(stateGeneric, stateParam);
                            writer.WriteParameter(statefulSwitcherDelegate, callbackParam);
                        },
                        writeBody: static (writer, _) =>
                        {
                            const string switcher = "switcher";
                            writer.AppendLine($"{switcherType} {switcher} = new {switcherType}(this.{unionField});");
                            writer.AppendLine($"{callbackParam}.Invoke({stateParam}, ref {switcher});");
                        });
                }
            }

            return writer;

            static void WriteStatelessSwitchMethod(CodeWriter writer)
            {
                writer.WriteMethod<object?>(
                    null,
                    "public void",
                    switchMethod,
                    writeParameters: static (writer, _) =>
                    {
                        writer.WriteParameter(statelessSwitcherDelegate, callbackParam);
                    },
                    writeBody: static (writer, _) =>
                    {
                        const string switcher = "switcher";
                        writer.AppendLine($"{switcherType} {switcher} = new {switcherType}(this);");
                        writer.AppendLine($"{callbackParam}.Invoke(ref {switcher});");
                    });
            }

            static void WriteStatefulSwitchMethod(CodeWriter writer)
            {
                using (writer.AppendLine($"public {configuratorType} {switchMethod}()")
                           .BeginBlock())
                {
                    const string configurator = "configurator";
                    writer.AppendLine($"{configuratorType} {configurator} = new {configuratorType}(this);");
                    writer.AppendLine($"return {configurator};");
                }
            }
        }
    }
}