# MartinsDi

**A source-generated Dependency Injection framework that leaves object construction to you.**

MartinsDi is a lightweight C# Dependency Injection framework built around a simple philosophy:

> You should control how your objects are created. The DI framework should only take care of wiring their dependencies.

Unlike conventional DI containers, MartinsDi does not require you to register every class, describe constructors, configure factories, or delegate object construction to a container.

You create objects using ordinary C# code. MartinsDi uses source generation to discover dependency relationships and inject dependencies throughout your object graph.

## Why MartinsDi?

Traditional DI frameworks often combine two responsibilities:

1. Constructing objects.
2. Resolving and injecting dependencies.

This works well for many applications, but it also means that the framework increasingly dictates how your application must construct its objects.

Consider a conventional DI approach:

```csharp
services.AddSingleton<ILogger, FileLogger>();
services.AddTransient<ModuleB>();
services.AddTransient<ModuleA>();
var moduleA = serviceProvider.GetRequiredService<ModuleA>();
```

Now consider MartinsDi:

```csharp
Global.Context.Add(new FileLogger("Log_Default.txt"));
ModuleA moduleA = new ModuleA();
moduleA.InjectDependency(Global.Context);
```

The difference is intentional.

With MartinsDi, you retain complete freedom over object construction:

```csharp
private ModuleB _moduleB = new ModuleB();
```

```csharp
private ModuleB _moduleB = ModuleBFactory.Create();
```

```csharp
private ModuleB _moduleB = new ModuleB(new SpecialConfiguration());
```

These are all ordinary C# expressions. MartinsDi doesn't need to know how the objects were created.

It only needs to know which objects participate in dependency injection.

## Core Features

### 1. Unrestricted Object Construction

MartinsDi doesn't take ownership of your construction logic.

You can use:

- Constructors with arbitrary arguments.
- Static factory methods.
- Factory classes.
- Conditional construction.
- Custom initialization logic.
- Any other valid C# object creation technique.

There is no need to describe constructors through attributes or encode C# expressions inside strings.

Your application remains ordinary C#.

### 2. Hierarchical Dependency Contexts

MartinsDi uses hierarchical dependency contexts to control dependency visibility.

An object can introduce dependencies into its own context. Those dependencies become available to its descendants without affecting unrelated branches of the object graph.

For example:

```text
Global Context
  ILogger -> DefaultLogger
       |
       v
    ModuleA
      ILogger -> ModuleALogger
          |
          v
        ModuleB
          ILogger -> ModuleALogger
```

ModuleB inherits ModuleA's logger, while other branches can continue using the default logger.

This provides convenient local dependency overrides without modifying global registrations.

Each child context is an independent shallow copy of its parent's registrations. Registered object references remain shared.

### 3. Attribute-Based Dependency Declaration

Dependencies are declared directly on the fields that participate in injection.

**Add a dependency to the context:**

```csharp
partial class ModuleA : IInjectable {
    [AddToContext]
    private ILogger? _logger = new FileLogger("Log_ModuleA.txt");
}
```

The logger is introduced into ModuleA's dependency context and becomes available to its descendants.

**Inject a dependency from the context:**

```csharp
partial class ModuleB : IInjectable {
    [InjectFromContext]
    private ILogger? _logger;
}
```

MartinsDi automatically generates the code necessary to resolve and assign the field.

No manual service lookup is required inside ModuleB.

### 4. Source-Generated Injection

MartinsDi uses C# source generators to produce injection code at compile time.

For example, the following declaration:

```csharp
partial class ModuleB : IInjectable {
    [InjectFromContext]
    private ILogger? _logger;
}
```

Generates (for showcase, not all details included):

```csharp
partial class ModuleB : IInjectable {
    public void InjectDependency(DependencyContext dependencyContext) {
        _logger = dependencyContext.Get<ILogger>();
    }
}
```

This provides several benefits:

- Dependency wiring is generated at compile time.
- No need for runtime reflection to perform generated field injection.
- Injection logic can be inspected and debugged.
- Less handwritten boilerplate.

### 5. Explicit Injection Lifecycle

An object should not be injected repeatedly.

MartinsDi uses an injection-state guard to prevent accidental re-injection.

Attempting to inject an already-injected object results in an `InvalidOperationException`.

This helps prevent accidental dependency replacement and unexpected changes to an initialized object graph.

## Complete Example

[Program.cs](MartinsDi.Example/Program.cs)

In this example:

1. A default logger is registered in the global context.
2. Both ModuleA and ModuleB are constructed using ordinary C#.
3. ModuleA introduces its own logger into its dependency context.
4. ModuleA._moduleB inherits ModuleA's context, it receives ModuleA's logger.
5. Top level moduleB uses the global default logger.

In the generated InjectDependency method:

1. Check if injected throw InvalidOperationException.
2. Assign field with [InjectFromContext] from the dependency context.
3. Create new DependencyContext from previous.
4. Add fields with [AddToContext] to the new context.
5. For each field, if it is IInjectable, call InjectDependency with the new context on it.
6. Mark object as injected.

## Why Choose MartinsDi?

### You don't want your DI framework to dictate object construction

Your factories, constructors, and initialization logic belong to your application.

MartinsDi doesn't require you to translate them into a separate registration system.

### You prefer explicit object composition

You can see where objects are created and how they relate to one another directly in C# code.

There is no need to search through a large collection of registrations to understand how an object was constructed.

### You need local dependency overrides

Hierarchical contexts make it possible for individual modules or object branches to introduce their own dependencies without modifying the global environment.

### You want compile-time-generated injection

Generated C# makes the injection process easier to inspect and avoids requiring runtime reflection for the generated injection operations.

### You prefer a framework that assists rather than controls

MartinsDi automates dependency wiring while leaving architectural decisions in the hands of the developer.

## Design Philosophy

MartinsDi follows three principles:

**1. Trust the developer.**

The developer knows how their objects should be constructed and how to manage lifetimes. The framework should not impose unnecessary restrictions.

**2. Automate repetitive work.**

Dependency propagation and field assignment are mechanical operations. They should be generated rather than handwritten.

**3. Keep the runtime simple.**

Prefer straightforward generated C# over complicated runtime resolution mechanisms when the dependency relationships are already known through the object graph.

## When Should You Use MartinsDi?

MartinsDi is particularly suitable for:

- GUI applications with hierarchical component structures.
- Modular applications.
- Plugin architectures.
- Applications with custom object factories.
- Systems where object construction is already managed by application code.
- Projects that prefer compile-time-generated dependency wiring.

It may be less suitable if you specifically need a mature, container-centric ecosystem with extensive lifetime management, automatic constructor resolution, open generic registrations, and established integrations.

## Summary

MartinsDi takes a different approach to Dependency Injection.

It does not attempt to become the authority responsible for creating every object in your application.

Instead, it lets you construct your objects however you want, then automatically wires their dependencies through source-generated code and hierarchical dependency contexts.

**You write the construction logic. MartinsDi takes care of the dependency wiring.**

That's the idea behind MartinsDi.
