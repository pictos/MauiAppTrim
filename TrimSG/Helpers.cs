using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;

namespace TrimSG;


static partial class Test
{
	public static partial void TestX(this IEnumerable<string> source);
}


static partial class Test
{
	public static partial void TestX(this IEnumerable<string> source)
	{

	}
}


//static class SourceGeneratorContextExtensions
//{
//	private const string SourceItemGroupMetadata = "build_metadata.AdditionalFiles.SourceItemGroup";

//	public static string GetMSBuildProperty(
//		this IncrementalGeneratorInitializationContext context,
//		string name,
//		string defaultValue = "")
//	{
//		context.AnalyzerConfigOptions.GlobalOptions.TryGetValue($"build_property.{name}", out var value);
//		return value ?? defaultValue;
//	}

//	public static string[] GetMSBuildItems(this SourceGeneratorContext context, string name)
//		=> context
//			.AdditionalFiles
//			.Where(f => context.AnalyzerConfigOptions
//				.GetOptions(f)
//				.TryGetValue(SourceItemGroupMetadata, out var sourceItemGroup)
//				&& sourceItemGroup == name)
//			.Select(f => f.Path)
//			.ToArray();
//}


static class Helpers
{
	public static IEnumerable<INamedTypeSymbol> GetNamedTypeSymbols(this INamespaceSymbol namespaceSymbol)
	{
		var stack = new Stack<INamespaceSymbol>();
		stack.Push(namespaceSymbol);

		while (stack.Count > 0)
		{
			var namespaceSymbolFromStack = stack.Pop();

			foreach (var member in namespaceSymbolFromStack.GetMembers())
			{
				if (member is INamespaceSymbol memberAsNamespace)
				{
					stack.Push(memberAsNamespace);
				}
				else if (member is INamedTypeSymbol memberAsNamedTypeSymbol)
				{
					yield return memberAsNamedTypeSymbol;
				}
			}
		}
	}

	public static INamedTypeSymbol? IsFromType(this INamedTypeSymbol? child, HashSet<INamedTypeSymbol> visited)
	{
		if (child is null)
			return null;

		var current = child;

		while (current is not null)
		{
			foreach (var visitedType in visited)
			{
				if (SymbolEqualityComparer.Default.Equals(current, visitedType))
					return visitedType;
			}

			current = current.BaseType;
		}

		return null;
	}


	public static bool IsFromType(this INamedTypeSymbol? child, INamedTypeSymbol parent)
	{
		if (child is null)
			return false;

		_ = parent ?? throw new NullReferenceException("Parent can't be null");

		var current = child;

		while (current is not null)
		{
			if (SymbolEqualityComparer.Default.Equals(current, parent))
				return true;

			current = current.BaseType;
		}

		return false;
	}

	public static void AddRange<T>(this HashSet<T> hash, IEnumerable<T> collection)
	{
		foreach (var item in collection)
		{
			hash.Add(item);
		}
	}
}
