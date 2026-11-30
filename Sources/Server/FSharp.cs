namespace Belin.UI;

using Microsoft.FSharp.Control;
using Microsoft.FSharp.Core;
using Microsoft.FSharp.Reflection;
using System.Collections;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

/// <summary>
/// Contains operations for working with discriminated unions.
/// </summary>
public static class FSharpUnion {

	/// <summary>
	/// A cache of cases ​​from discriminated unions.
	/// </summary>
	private static readonly ConcurrentDictionary<Type, UnionCaseInfo[]> cache = [];

	/// <summary>
	/// Gets the cases of a discriminated union type.
	/// </summary>
	/// <typeparam name="T">The type of the discriminated union.</typeparam>
	/// <returns>An array of the cases of the given union type.</returns>
	/// <exception cref="InvalidOperationException">The specified type is not a discriminated union.</exception>
	public static UnionCaseInfo[] GetCases<T>() where T: IComparable, IComparable<T>, IEquatable<T>, IStructuralComparable, IStructuralEquatable {
		var unionType = typeof(T);
		if (cache.TryGetValue(unionType, out var cachedCases)) return cachedCases;

		var bindingFlags = BindingFlags.NonPublic | BindingFlags.Public;
		if (!FSharpType.IsUnion(unionType, bindingFlags)) throw new InvalidOperationException($"The type \"{unionType.Name}\" is not a discriminated union.");
		return cache[unionType] = FSharpType.GetUnionCases(unionType, bindingFlags);
	}

	/// <summary>
	/// Gets the cases of a discriminated union type.
	/// </summary>
	/// <typeparam name="T">The type of the discriminated union.</typeparam>
	/// <returns>An array of the cases of the given union type.</returns>
	/// <exception cref="InvalidOperationException">The specified type is not an eligible union type.</exception>
	public static T[] GetValues<T>() where T: IComparable, IComparable<T>, IEquatable<T>, IStructuralComparable, IStructuralEquatable =>
		[.. GetCases<T>().Select(unionCase => {
			if (unionCase.GetFields().Length > 0) throw new InvalidOperationException($"The case \"{unionCase.Name}\" requires arguments to be instantiated.");
			return (T) FSharpValue.MakeUnion(unionCase, [], BindingFlags.NonPublic | BindingFlags.Public);
		})];

	/// <summary>
	/// Converts the name of a union case to an equivalent union object.
	/// </summary>
	/// <typeparam name="T">The type of the discriminated union.</typeparam>
	/// <param name="name">A string containing the name to convert.</param>
	/// <param name="ignoreCase">Value indicating whether to ignore case.</param>
	/// <returns>A union case of the specified type, whose value is represented by the given name.</returns>
	/// <exception cref="InvalidOperationException">The specified type is not an eligible union type.</exception>
	public static T Parse<T>(string name, bool ignoreCase = false) where T: IComparable, IComparable<T>, IEquatable<T>, IStructuralComparable, IStructuralEquatable {
		var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
		var unionCase = GetCases<T>().Single(unionCase => unionCase.Name.Equals(name, comparison));
		if (unionCase.GetFields().Length > 0) throw new InvalidOperationException($"The case \"{unionCase.Name}\" requires arguments to be instantiated.");
		return (T) FSharpValue.MakeUnion(unionCase, [], BindingFlags.NonPublic | BindingFlags.Public);
	}

	/// <summary>
	/// Converts the name of a union case to an equivalent union object.
	/// </summary>
	/// <typeparam name="T">The type of the discriminated union.</typeparam>
	/// <param name="name">A string containing the name to convert.</param>
	/// <param name="unionCase">A union case of the specified type, whose value is represented by the given name.</param>
	/// <returns><see langword="true"/> if the name was converted successfully, otherwise <see langword="false"/>.</returns>
	public static bool TryParse<T>(string name, [NotNullWhen(true)] out T? unionCase) where T: IComparable, IComparable<T>, IEquatable<T>, IStructuralComparable, IStructuralEquatable =>
		TryParse(name, false, out unionCase);

	/// <summary>
	/// Converts the name of a union case to an equivalent union object.
	/// </summary>
	/// <typeparam name="T">The type of the discriminated union.</typeparam>
	/// <param name="name">A string containing the name to convert.</param>
	/// <param name="ignoreCase">Value indicating whether to ignore case.</param>
	/// <param name="unionCase">A union case of the specified type, whose value is represented by the given name.</param>
	/// <returns><see langword="true"/> if the name was converted successfully, otherwise <see langword="false"/>.</returns>
	public static bool TryParse<T>(string name, bool ignoreCase, [NotNullWhen(true)] out T? unionCase) where T: IComparable, IComparable<T>, IEquatable<T>, IStructuralComparable, IStructuralEquatable {
		try {
			unionCase = Parse<T>(name, ignoreCase);
			return true;
		}
		catch (InvalidOperationException) {
			unionCase = default;
			return false;
		}
	}

	extension<T>(T) where T: IComparable, IComparable<T>, IEquatable<T>, IStructuralComparable, IStructuralEquatable {
		/// <summary>
		/// Gets the cases of a discriminated union type.
		/// </summary>
		/// <returns>An array of the cases of the given union type.</returns>
		/// <exception cref="InvalidOperationException">The specified type is not an eligible union type.</exception>
		public static T[] GetUnionCases() => GetValues<T>();
	}
}

/// <summary>
/// Provides extension members for interoperability with F#.
/// </summary>
public static class FSharpExtensions {

	extension<T>(FSharpAsync<T> fSharpAsync) {
		/// <summary>
		/// Executes a computation in the thread pool.
		/// </summary>
		/// <param name="cancellationToken">The token to cancel the operation.</param>
		/// <returns>A task that will be completed in the corresponding state once the computation terminates.</returns>
		public Task<T> Start(CancellationToken cancellationToken = default) => FSharpAsync.StartImmediateAsTask(fSharpAsync, cancellationToken);
	}

	extension<T>(FSharpOption<T>? fSharpOption) where T: struct {
		/// <summary>
		/// Converts this option to a nullable value.
		/// </summary>
		/// <returns>The result value, which is <see langword="null"/> if the input was <see cref="FSharpOption{T}.None"/>.</returns>
		public T? ToNullable() => fSharpOption is null ? default : OptionModule.ToNullable(fSharpOption);
	}

	extension<T>(FSharpOption<T>? fSharpOption) where T: class {
		/// <summary>
		/// Converts this option to a potentially null value.
		/// </summary>
		/// <returns>The result value, which is <see langword="null"/> if the input was <see cref="FSharpOption{T}.None"/>.</returns>
		public T? ToObject() => fSharpOption is null ? default : OptionModule.ToObj(fSharpOption);
	}
}
