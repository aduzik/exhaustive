using System.Collections.Immutable;

using Microsoft.CodeAnalysis;

namespace Exhaustive;

using static DiagnosticCategories;
using static DiagnosticIds;

public static class Diagnostics
{
    static Diagnostics()
    {
        SupportedDiagnostics =
        [
            UnionStructMustBePartial,
            KindEnumNameClash,
            KindNameMustBeIdentifier,
            ImplicitConversionsNotPossible,
        ];
    }

    public static readonly ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics;

    public static readonly DiagnosticDescriptor UnionStructMustBePartial =
        new(UnionStructMustBePartialId,
            "A union struct declaration must be partial",
            "The struct {0} must be partial to be used as a union",
            Usage,
            DiagnosticSeverity.Error,
            isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor KindEnumNameClash =
        new(KindEnumNameClashId,
            "A union's generated enum must have a unique name",
            "The union '{0}' can't generate the enum '{1}' because {2}. Set KindName on the [Union] attribute to choose another name.",
            Usage,
            DiagnosticSeverity.Error,
            isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor KindNameMustBeIdentifier =
        new(KindNameMustBeIdentifierId,
            "A union's KindName must be a valid identifier",
            "The KindName '{0}' for the union '{1}' isn't a valid C# identifier",
            Usage,
            DiagnosticSeverity.Error,
            isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ImplicitConversionsNotPossible =
        new(ImplicitConversionsNotPossibleId,
            "A union's implicit conversions must be possible for all of its cases",
            "The union '{0}' can't have implicit conversions because {1}. Set ImplicitConversions = false on the [Union] attribute.",
            Usage,
            DiagnosticSeverity.Error,
            isEnabledByDefault: true);
}

public static class DiagnosticProperties
{
    /// <summary>
    /// An unused enum name that the code fix can set as the union's <c>KindName</c>.
    /// </summary>
    public const string SuggestedKindName = nameof(SuggestedKindName);
}

public static class DiagnosticIds
{
    public const string UnionStructMustBePartialId = "EX0001";
    public const string KindEnumNameClashId = "EX0002";
    public const string KindNameMustBeIdentifierId = "EX0003";
    public const string ImplicitConversionsNotPossibleId = "EX0004";
}

public static class DiagnosticCategories
{
    public const string Usage = nameof(Usage);
}