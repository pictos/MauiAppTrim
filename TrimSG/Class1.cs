using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace TrimSG;

[Generator]
public class TrimmableSG : IIncrementalGenerator
{
	static HashSet<INamedTypeSymbol> mauiViews = new(SymbolEqualityComparer.Default);
	const string mauiControlsAssembly = "Microsoft.Maui.Controls";
	const string mauiVisualElement = "Microsoft.Maui.Controls.VisualElement";

	static object? mauiCacheObject;
	public void Initialize(IncrementalGeneratorInitializationContext context)
	{

#if DEBUG
		Debugger.Launch();
#endif

		//var mauiTypes = context.CompilationProvider.Select(ProcessMauiTypes);

		var userGeneratedClassesProvider = context.SyntaxProvider.CreateSyntaxProvider
			(
			static (syntaxNode, _) => syntaxNode is ClassDeclarationSyntax { BaseList: not null },
			ProcessClases
			)
			.Collect()
			.SelectMany(static (x,_) => Deduplicate(x));

		//userGeneratedClassesProvider.Collect()
		//	.Combine(mauiTypes)
		//	.SelectMany(static (x, _) => Deduplicate(x.Left));

		//mauiTypes.Combine(userGeneratedClassesProvider.Collect())

		//	.SelectMany(static (x, _) => Deduplicate(x));


		context.RegisterSourceOutput(userGeneratedClassesProvider, ExecuteUserClass);
	}

	private static ImmutableArray<MauiType> Deduplicate((HashSet<INamedTypeSymbol> Left, ImmutableArray<MauiType> Right) x)
	{
		return Deduplicate(x.Right);
	}

	static void ExecuteUserClass(SourceProductionContext context, MauiType mauiType)
	{
		{
			var source = $"// Auto-generated for {mauiType.ClassName}\nnamespace {mauiType.Namespace}; class {mauiType.ClassName}_Generated {{}}";
			context.AddSource($"{mauiType.ClassName}.g.cs", source);
		}
	}

	static ImmutableArray<MauiType> Deduplicate(ImmutableArray<MauiType> collectedValues)
	{
		var hash = new HashSet<MauiType>();

		foreach (var value in collectedValues)
		{
			if (value == default)
			{
				continue;
			}

			hash.Add(value);
		}

		return [.. hash];
	}


	static HashSet<INamedTypeSymbol> ProcessMauiTypes(Compilation compilation, CancellationToken token)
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

		//var hash = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);

		var visualElementSymbol = compilation.GetTypeByMetadataName(mauiVisualElement)
			?? throw new Exception("You aren't using Maui library!");

		Debug.Assert(mauiAssembly is not null);
		var views = GetMauiTypesThatImplementsVisualElement(mauiAssembly, visualElementSymbol);

		mauiViews.AddRange(views);
		return mauiViews;
	}

	static MauiType ProcessClases(GeneratorSyntaxContext context, CancellationToken token)
	{
		if (mauiViews.Count is 0)
		{
			mauiCacheObject = null;
			var compilation = context.SemanticModel.Compilation;

			_ = ProcessMauiTypes(compilation, token);
		}


		var classSymbol = (INamedTypeSymbol?)context.SemanticModel.GetDeclaredSymbol(context.Node);
		var parent = classSymbol.IsFromType(mauiViews);

		if (parent is null)
		{
			return default;
		}


		return new MauiType(parent.Name, parent.ContainingNamespace.ToDisplayString());
	}

	static IEnumerable<INamedTypeSymbol> GetMauiTypesThatImplementsVisualElement(IAssemblySymbol mauiAssemblySymbol, INamedTypeSymbol visualElementSymbol)
	{
		return mauiAssemblySymbol.GlobalNamespace.GetNamedTypeSymbols().Where(x => x.BaseType.IsFromType(visualElementSymbol));
	}

}

readonly record struct MauiType(string ClassName, string Namespace);
