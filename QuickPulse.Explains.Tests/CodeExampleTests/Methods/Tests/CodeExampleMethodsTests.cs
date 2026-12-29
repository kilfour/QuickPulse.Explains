using QuickPulse.Arteries;
using QuickPulse.Explains.Monastery;
using QuickPulse.Explains.Tests.CodeExampleTests.Methods.Models;
using QuickPulse.Explains.Text;

namespace QuickPulse.Explains.Tests.CodeExampleTests.Methods.Tests;

public class CodeExampleMethodsTests
{
    [Fact]
    public void Check()
    {
        var collector = Collect.ValuesOf<string>();
        TheScribe.GetArtery = a => collector;
        Explain.This<MethodsModel>("Whatever");
        var reader = LinesReader.FromStringList([.. collector.Values]);

        Assert.Equal("# Methods Model", reader.NextLine());

        Assert.Equal("```csharp", reader.NextLine());
        Assert.Equal("public int MethodOne() { return 42; }", reader.NextLine());
        Assert.Equal("```", reader.NextLine());

        Assert.Equal("```csharp", reader.NextLine());
        Assert.Equal(
@"public int MethodTwo()
{
    return 42;
}", reader.NextLine());
        Assert.Equal("```", reader.NextLine());

        Assert.Equal("```csharp", reader.NextLine());
        Assert.Equal("public int MethodThree() => 42;", reader.NextLine());
        Assert.Equal("```", reader.NextLine());

        Assert.Equal("```csharp", reader.NextLine());
        Assert.Equal(
@"public int MethodFour()
    => 42;", reader.NextLine());
        Assert.Equal("```", reader.NextLine());

        Assert.True(reader.EndOfContent());
    }

}
