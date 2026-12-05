using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Generic;

public interface IReadOnlyList<out T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{
	T this[int index]
	{
		[DynamicDependency("InternalArray__IReadOnlyList_get_Item``1", typeof(Array))]
		get;
	}
}
