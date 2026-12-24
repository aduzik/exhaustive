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
            "The union '{0}' can't generate the enum '{1}' because {2}",
            Usage,
            DiagnosticSeverity.Error,
            isEnabledByDefault: true);
}

public static class DiagnosticIds
{
    public const string UnionStructMustBePartialId = "EX0001";
    public const string KindEnumNameClashId = "EX0002";
}

public static class DiagnosticCategories
{
    public const string Usage = nameof(Usage);
}