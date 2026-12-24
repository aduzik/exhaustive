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
}

public static class DiagnosticIds
{
    public const string UnionStructMustBePartialId = "EX0001";
    public const string KindEnumNameClashId = "EX0002";
    public const string KindNameMustBeIdentifierId = "EX0003";
}

public static class DiagnosticCategories
{
    public const string Usage = nameof(Usage);
}