using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace TrimSG;

[Generator]
public class TrimmableSG : IIncrementalGenerator
{
	static readonly HashSet<INamedTypeSymbol> mauiViews = new(SymbolEqualityComparer.Default);
	const string mauiControlsAssembly = "Microsoft.Maui.Controls";
	const string mauiVisualElement = "Microsoft.Maui.Controls.VisualElement";

	static object? mauiCacheObject;
	public void Initialize(IncrementalGeneratorInitializationContext context)
	{

#if DEBUG
		Debugger.Launch();
#endif

		if (mauiViews.Count == 0)
		{
			mauiCacheObject = null;
		}

		var mauiTypes = context.CompilationProvider.Select(ProcessMauiTypes);

		var userGeneratedClassesProvider = context.SyntaxProvider.CreateSyntaxProvider
			(
			static (syntaxNode, _) => syntaxNode is ClassDeclarationSyntax { BaseList: not null },
			ProcessClases
			);

		context.RegisterSourceOutput(mauiTypes, Execute);
		context.RegisterSourceOutput(userGeneratedClassesProvider, ExecuteUserClass);
	}

	private void Execute(SourceProductionContext context, object arg2)
	{
		var source = "namespace MyType; class Test {}";
		context.AddSource("teste.g.cs", source);
	}

	private void ExecuteUserClass(SourceProductionContext context, object? userClassObj)
	{
		if (userClassObj is INamedTypeSymbol userClass)
		{
			var source = $"// Auto-generated for {userClass.Name}\nnamespace {userClass.ContainingNamespace}; class {userClass.Name}_Generated {{}}";
			context.AddSource($"{userClass.Name}.g.cs", source);
		}
	}

	object ProcessMauiTypes(Compilation compilation, CancellationToken token)
	{
		var mauiAssembly = default(IAssemblySymbol);

		foreach (var assemlbySymbol in compilation.SourceModule.ReferencedAssemblySymbols)
		{

			if (assemlbySymbol.Name == mauiControlsAssembly)
			{
				if (mauiAssembly is not null)
				{
					throw new InvalidOperationException("It should be just one Maui reference");
				}

				mauiAssembly = assemlbySymbol;
			}
		}


		var visualElementSymbol = compilation.GetTypeByMetadataName(mauiVisualElement)
			?? throw new Exception("You aren't using Maui library!");

		Debug.Assert(mauiAssembly is not null);
		var views = GetMauiTypesThatImplementsVisualElement(mauiAssembly, visualElementSymbol);

		mauiViews.AddRange(views);

		return mauiCacheObject ??= new();
	}

	static object? ProcessClases(GeneratorSyntaxContext context, CancellationToken token)
	{
		var compilation = context.SemanticModel.Compilation;

		var visualElementSymbol = compilation.GetTypeByMetadataName(mauiVisualElement)
			?? throw new Exception("You aren't using Maui library!");

		var classSymbol = (INamedTypeSymbol?)context.SemanticModel.GetDeclaredSymbol(context.Node);

		if (classSymbol is null || !classSymbol.IsFromType(visualElementSymbol))
		{
			return null;
		}

		return classSymbol;

	}

	static IEnumerable<INamedTypeSymbol> GetMauiTypesThatImplementsVisualElement(IAssemblySymbol mauiAssemblySymbol, INamedTypeSymbol visualElementSymbol)
	{
		return mauiAssemblySymbol.GlobalNamespace.GetNamedTypeSymbols().Where(x => x.BaseType.IsFromType(visualElementSymbol));
	}

}
