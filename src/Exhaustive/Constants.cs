namespace Exhaustive;

public static class Constants
{
    public const string StateInterfaceType = "IExhaustiveState";
    public const string StateStructType = "ExhaustiveState";
    public const string KindField = "__exhaustive_kind__";
    public const string StateField = "__exhaustive_state__";
    public const string KindProperty = "Kind";
    public const string GeneratorName = "Exhaustive." + nameof(UnionSourceGenerator);
    public const string GeneratorVersion = "1.0.0.0";
    public const string StateAccessor = $"(({StateInterfaceType}){StateField})";
    public const string UndefinedKind = "Undefined";
    public const string StateRefField = "_ref";

    public const string GeneratedAttributeText =
        $"""[global::System.CodeDom.Compiler.GeneratedCodeAttribute("{GeneratorName}", "{GeneratorVersion}")]""";

    public const string EditorBrowsableAttributeText =
        "[global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Never)]";
}