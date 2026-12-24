using System.Runtime.CompilerServices;

namespace Exhaustive.Tests;

public static class ModuleInit
{
    [ModuleInitializer]
    public static void Initialize()
    {
        VerifySourceGenerators.Initialize();
    }
}