using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Generic;

public interface IEnumerable<out T> : IEnumerable where T : allows ref struct
{
	[DynamicDependency("InternalArray__IEnumerable_GetEnumerator``1 ", typeof(Array))]
	new IEnumerator<T> GetEnumerator();
}
