using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Generic;

public interface IReadOnlyCollection<out T> : IEnumerable<T>, IEnumerable
{
	int Count
	{
		[DynamicDependency("InternalArray__IReadOnlyCollection_get_Count", typeof(Array))]
		get;
	}
}
