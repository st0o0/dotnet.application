namespace ProjectName.Core;

/// <summary>Derives a valid Akka.NET actor system name from other names.</summary>
public static class ActorSystemNaming
{
    /// <summary>
    /// Converts an assembly name into an actor system name matching <c>^[a-zA-Z0-9][a-zA-Z0-9-]*$</c>.
    /// Every character outside the ASCII set <c>[A-Za-z0-9-]</c> (including '.', '_', spaces and non-ASCII letters or digits)
    /// is replaced by '-'. If the result starts with '-', the letter 'a' is prefixed.
    /// </summary>
    /// <param name="assemblyName">The assembly name, for example <c>My.App</c>.</param>
    /// <returns>The actor system name, for example <c>My-App</c>; <c>.Hidden</c> becomes <c>a-Hidden</c>.</returns>
    public static string FromAssemblyName(string assemblyName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(assemblyName);

        var name = string.Create(assemblyName.Length, assemblyName, static (span, source) =>
        {
            for (var i = 0; i < source.Length; i++)
            {
                span[i] = char.IsAsciiLetterOrDigit(source[i]) ? source[i] : '-';
            }
        });

        return name[0] == '-' ? "a" + name : name;
    }
}
