using MartinsDi;
using MartinsDi.Logging;

Global.Context.Add(new ConsoleLogger().DefaultFormatter(log => "Global Logging"));
ModuleA moduleA = new ModuleA();
moduleA.InjectDependency(Global.Context);
ModuleB moduleB = new ModuleB();
moduleB.InjectDependency(Global.Context);
moduleA.CallLogger();// "ModuleA Logging"
moduleA.CallModuleBLogger();// "ModuleA Logging"
moduleB.CallLogger();// "Global Logging"

partial class ModuleA : IInjectable {
    [AddToContext]
    private ILogger? _logger = new ConsoleLogger().DefaultFormatter(log => "ModuleA Logging");
    private ModuleB? _moduleB = new ModuleB();
    public void CallLogger() {
        _logger?.Log(new());
    }
    public void CallModuleBLogger() {
        _moduleB?.CallLogger();
    }
}

partial class ModuleB : IInjectable {
    [InjectFromContext]
    private ILogger? _logger;

    public void CallLogger() {
        _logger?.Log(new());
    }
}

/*Generated code will look like this:
partial class ModuleA : IInjectable {
    public bool IsInjected { get; private set; }
    public void InjectDependency(DependencyContext dependencyContext) {
        if (IsInjected) throw new InvalidOperationException("Dependency already injected.");
        dependencyContext = new(dependencyContext);
        if (_logger != null) dependencyContext.Add(_logger);
        if (_logger is IInjectable _logger_injectable) _logger_injectable.InjectDependency(dependencyContext);
        if (_moduleB is IInjectable _moduleB_injectable) _moduleB_injectable.InjectDependency(dependencyContext);
        IsInjected = true;
    }
}

partial class ModuleB : IInjectable {
    public bool IsInjected { get; private set; }
    public void InjectDependency(DependencyContext dependencyContext) {
        if (IsInjected) throw new InvalidOperationException("Dependency already injected.");
        _logger = dependencyContext.Get<ILogger>();
        dependencyContext = new(dependencyContext);
        IsInjected = true;
    }
}*/