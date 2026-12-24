namespace QuickPulse.Explains.Tests.CodeExampleTests.Methods.Models;

[DocFile]
[DocExample(typeof(MethodsModel), nameof(MethodOne))]
[DocExample(typeof(MethodsModel), nameof(MethodTwo))]
[DocExample(typeof(MethodsModel), nameof(MethodThree))]
[DocExample(typeof(MethodsModel), nameof(MethodFour))]
public class MethodsModel
{
    [CodeExample]
    public int MethodOne() { return 42; }

    [CodeExample]
    public int MethodTwo()
    {
        return 42;
    }

    [CodeExample]
    public int MethodThree() => 42;

    [CodeExample]
    public int MethodFour()
        => 42;
}
