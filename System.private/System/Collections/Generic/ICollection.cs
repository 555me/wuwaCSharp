using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Generic;

public interface ICollection<T> : IEnumerable<T>, IEnumerable
{
	int Count
	{
		[DynamicDependency("InternalArray__ICollection_get_Count", typeof(Array))]
		get;
	}

	bool IsReadOnly
	{
		[DynamicDependency("InternalArray__ICollection_get_IsReadOnly", typeof(Array))]
		get;
	}

	[DynamicDependency("InternalArray__ICollection_Add``1", typeof(Array))]
	void Add(T item);

	[DynamicDependency("InternalArray__ICollection_Clear", typeof(Array))]
	void Clear();

	[DynamicDependency("InternalArray__ICollection_Contains``1", typeof(Array))]
	bool Contains(T item);

	[DynamicDependency("InternalArray__ICollection_CopyTo``1", typeof(Array))]
	void CopyTo(T[] array, int arrayIndex);

	[DynamicDependency("InternalArray__ICollection_Remove``1", typeof(Array))]
	bool Remove(T item);
}
