using pract11_trpo_var9.Composite;
using pract11_trpo_var9.Proxy;

namespace pract11_trpo_var9.Services;

public sealed class CourseContext
{
    public CourseContext()
    {
        Course = new Course();
        var storage = new CourseJsonStorage();
        var realOperations = new CourseOperations(Course, storage);
        Operations = new CourseAccessProxy(realOperations);
    }

    public Course Course { get; }

    public CourseAccessProxy Operations { get; }
}
