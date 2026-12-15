namespace MartinsDi;

public class DependencyContext {
    public DependencyContext() { }
    public DependencyContext(DependencyContext parent) {
        _parent = parent;
    }

    private DependencyContext? _parent;

    private Dictionary<Type, object> _instances = new Dictionary<Type, object>();
    public void Add<T>(T instance) where T : class {
        _instances[typeof(T)] = instance;
    }

    public T? Get<T>() where T : class {
        DependencyContext? current = this;
        while (current != null) {
            if (current._instances.TryGetValue(typeof(T), out object? instance)) return (T)instance;
            current = current._parent;
        }
        return null;
    }
}