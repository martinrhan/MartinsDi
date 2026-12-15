using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MartinsDi.SourceGenerator;

[Generator]
public class InjectDependencyGenerator : IIncrementalGenerator {
    public void Initialize(IncrementalGeneratorInitializationContext context) {
        var provider_syntaxContext_classes = context.SyntaxProvider
            .CreateSyntaxProvider(
                static (node, _) =>
                    node is ClassDeclarationSyntax classDeclaration &&
                    classDeclaration.Modifiers.Any(SyntaxKind.PartialKeyword) &&
                    classDeclaration.BaseList.Types.Any(baseType => baseType.Type is IdentifierNameSyntax identifier && identifier.Identifier.Text == "IInjectable")
                ,
                static (syntaxContext, _) => syntaxContext
            );
        context.RegisterSourceOutput(provider_syntaxContext_classes, static (context, syntaxContext) => {
            var classDeclaratoin = (ClassDeclarationSyntax)syntaxContext.Node;
            var usings = classDeclaratoin.SyntaxTree.GetRoot().DescendantNodes()
                .OfType<UsingDirectiveSyntax>()
                .Select(usingDirective => usingDirective);
            string str_usings = string.Join("\n", usings);
            string str_namespace = classDeclaratoin.FirstAncestorOrSelf<BaseNamespaceDeclarationSyntax>()?.Name.ToString();
            var fieldDeclarations = classDeclaratoin.Members.OfType<FieldDeclarationSyntax>().ToList();
            var list_fieldDeclarations_injectFromContext = new List<FieldDeclarationSyntax>();
            var list_fieldDeclarations_addToContext = new List<FieldDeclarationSyntax>();
            foreach (var fieldDeclaration in fieldDeclarations) {
                foreach (var attribute in fieldDeclaration.AttributeLists.SelectMany(al => al.Attributes)) {
                    if (attribute.Name.ToString() == "InjectFromContext")
                        list_fieldDeclarations_injectFromContext.Add(fieldDeclaration);
                    if (attribute.Name.ToString() == "AddToContext")
                        list_fieldDeclarations_addToContext.Add(fieldDeclaration);
                }
            }
            IEnumerable<string> lines_injectFromContext = list_fieldDeclarations_injectFromContext.Select(fieldDeclaration => {
                string fieldName = fieldDeclaration.Declaration.Variables.First().Identifier.Text;
                string fieldType = fieldDeclaration.Declaration.Type.ToString();
                return $"{fieldName} = dependencyContext.Get<{fieldType}>();";
            });
            IEnumerable<string> lines_addToContext = list_fieldDeclarations_addToContext.Select(fieldDeclaration => {
                string fieldName = fieldDeclaration.Declaration.Variables.First().Identifier.Text;
                return $"if ({fieldName} != null) dependencyContext.Add({fieldName});";
            });
            IEnumerable<string> lines_injectIfInjectable = fieldDeclarations.Select(fieldDeclaration => {
                string fieldName = fieldDeclaration.Declaration.Variables.First().Identifier.Text;
                return $"if ({fieldName} is IInjectable {fieldName}_injectable) {fieldName}_injectable.InjectDependency(dependencyContext);";
            });
            string source = $$"""
            {{str_usings}}
            {{(string.IsNullOrEmpty(str_namespace) ? "" : $"\nnamespace {str_namespace};\n")}}
            public partial class {{classDeclaratoin.Identifier.Text}} : IInjectable {
                public bool IsInjected { get; private set; } = false;
                public void InjectDependency(DependencyContext dependencyContext) {
                    if (IsInjected) throw new InvalidOperationException("Dependency already injected.");
                    {{string.Join("\n       ", lines_injectFromContext)}}
                    dependencyContext = new(dependencyContext);
                    {{string.Join("\n       ", lines_addToContext)}}
                    {{string.Join("\n       ", lines_injectIfInjectable)}}
                    IsInjected = true;
                }
            }
            """;
            context.AddSource($"{(string.IsNullOrEmpty(str_namespace) ? "" : $"{str_namespace}.")}{classDeclaratoin.Identifier.Text}.MartinsDi.g.cs", source);
        });
    }
}