using System.Text.RegularExpressions;
using ProjectName.Core;

namespace ProjectName.Tests;

public sealed class ActorSystemNamingTests
{
    private static readonly Regex _validName = new("^[a-zA-Z0-9][a-zA-Z0-9-]*$", RegexOptions.None, TimeSpan.FromSeconds(1));

    public static TheoryData<string, string> Cases => new()
    {
        { "My.App.Service", "My-App-Service" },
        { "My_App", "My-App" },
        { "My App", "My-App" },
        { ".Hidden", "a-Hidden" },
        { "_Hidden", "a-Hidden" },
        { "Café", "Caf-" },
        { "Ünicode", "a-nicode" },
        { "MyApp", "MyApp" },
        { "My-App2", "My-App2" },
        { "1App", "1App" },
    };

    [Fact]
    public void FromAssemblyName_DottedName_ReplacesDotsWithDashes()
    {
        var name = ActorSystemNaming.FromAssemblyName("My.App.Service");

        Assert.Equal("My-App-Service", name);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void FromAssemblyName_Input_ReturnsExpectedName(string input, string expected)
    {
        var name = ActorSystemNaming.FromAssemblyName(input);

        Assert.Equal(expected, name);
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void FromAssemblyName_Input_ResultMatchesAkkaNamePattern(string input, string expected)
    {
        var name = ActorSystemNaming.FromAssemblyName(input);

        Assert.Equal(expected, name);
        Assert.Matches(_validName, name);
    }

    [Fact]
    public void FromAssemblyName_BlankName_Throws()
    {
        Assert.Throws<ArgumentException>(() => ActorSystemNaming.FromAssemblyName(" "));
    }
}
