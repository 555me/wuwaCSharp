using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Generic;

public interface IList<T> : ICollection<T>, IEnumerable<T>, IEnumerable
{
	T this[int index]
	{
		[DynamicDependency("InternalArray__get_Item``1", typeof(Array))]
		get;
		[DynamicDependency("InternalArray__set_Item``1", typeof(Array))]
		set;
	}

	[DynamicDependency("InternalArray__IndexOf``1", typeof(Array))]
	int IndexOf(T item);

	[DynamicDependency("InternalArray__Insert``1", typeof(Array))]
	void Insert(int index, T item);

	[DynamicDependency("InternalArray__RemoveAt", typeof(Array))]
	void RemoveAt(int index);
}
