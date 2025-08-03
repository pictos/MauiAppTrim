//using Microsoft.CodeAnalysis;
//using Microsoft.CodeAnalysis.CSharp.Syntax;
//using System;
//using System.Collections.Generic;
//using System.Collections.Immutable;
//using System.Diagnostics;
//using System.Text;
//using System.Threading;

//namespace TrimSG;

//internal class DumbFile
//{
//	public void Initialize(IncrementalGeneratorInitializationContext context)
//	{
//#if DEBUG
//		Debugger.Launch();
//#endif

//		// Process MAUI types to get a collection of visual elements
//		var mauiTypesProvider = context.CompilationProvider
//			.Select((compilation, ct) => GetMauiVisualElements(compilation, ct));

//		// User class provider filtered by class declaration with base list
//		var classSyntaxProvider = context.SyntaxProvider.CreateSyntaxProvider(
//			static (syntaxNode, _) => syntaxNode is ClassDeclarationSyntax { BaseList: not null },
//			static (context, ct) => context.Node);

//		// Combine the two providers so we can access MAUI types when processing user classes
//		var combinedProvider = mauiTypesProvider.Combine(classSyntaxProvider.Collect())
//			.SelectMany((data, ct) => ProcessUserClasses(data.Left, data.Right, ct))
//			.Where(type => type != default);a

//		// Register for output
//		context.RegisterSourceOutput(combinedProvider, ExecuteUserClass);
//	}

//	private static ImmutableArray<INamedTypeSymbol> GetMauiVisualElements(Compilation compilation, CancellationToken ct)
//	{
//		// Find MAUI assembly and visual element base type
//		var visualElementSymbol = compilation.GetTypeByMetadataName(mauiVisualElement);
//		if (visualElementSymbol == null)
//			return ImmutableArray<INamedTypeSymbol>.Empty;

//		// Find MAUI Controls assembly
//		IAssemblySymbol? mauiAssembly = null;
//		foreach (var assemblySymbol in compilation.SourceModule.ReferencedAssemblySymbols)
//		{
//			if (assemblySymbol.Name == mauiControlsAssembly)
//			{
//				mauiAssembly = assemblySymbol;
//				break;
//			}
//		}

//		if (mauiAssembly == null)
//			return ImmutableArray<INamedTypeSymbol>.Empty;

//		// Get MAUI types that derive from VisualElement
//		return GetMauiTypesThatImplementsVisualElement(mauiAssembly, visualElementSymbol)
//			.ToImmutableArray();
//	}

//	private static IEnumerable<MauiType> ProcessUserClasses(
//		ImmutableArray<INamedTypeSymbol> mauiTypes,
//		ImmutableArray<SyntaxNode> classSyntaxNodes,
//		CancellationToken ct)
//	{
//		if (mauiTypes.IsEmpty || classSyntaxNodes.IsEmpty)
//			yield break;

//		// Create lookup for faster checks
//		var mauiTypesSet = new HashSet<INamedTypeSymbol>(mauiTypes, SymbolEqualityComparer.Default);

//		foreach (var node in classSyntaxNodes)
//		{
//			if (node is not ClassDeclarationSyntax classDecl)
//				continue;

//			// Get the semantic model for this syntax node
//			var options = new SemanticModelProvider().GetSemanticModel(node.SyntaxTree);
//			if (options == null)
//				continue;

//			var classSymbol = options.GetDeclaredSymbol(classDecl);
//			if (classSymbol == null)
//				continue;

//			// Check if this class derives from any MAUI type
//			var mauiParent = classSymbol.IsFromType(mauiTypesSet);
//			if (mauiParent != null)
//			{
//				yield return new MauiType(
//					mauiParent.Name,
//					mauiParent.ContainingNamespace.ToDisplayString());
//			}
//		}
//	}
//}
