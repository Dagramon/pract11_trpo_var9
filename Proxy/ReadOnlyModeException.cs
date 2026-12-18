namespace pract11_trpo_var9.Proxy;

public sealed class ReadOnlyModeException : InvalidOperationException
{
    public ReadOnlyModeException(string message) : base(message)
    {
    }
}
