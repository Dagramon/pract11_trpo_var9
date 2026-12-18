namespace pract11_trpo_var9.Proxy;

public sealed class CourseOperationException : InvalidOperationException
{
    public CourseOperationException(string message) : base(message)
    {
    }
}
