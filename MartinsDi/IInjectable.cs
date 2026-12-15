namespace MartinsDi;

public interface IInjectable {
    public void InjectDependency(DependencyContext dependencyContext);
    public bool IsInjected { get; }
}