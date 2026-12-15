using System;
using System.Collections.Generic;
using System.Text;

namespace MartinsDi;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public class InjectFromContextAttribute : Attribute { }

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]

public class AddToContextAttribute : Attribute { }