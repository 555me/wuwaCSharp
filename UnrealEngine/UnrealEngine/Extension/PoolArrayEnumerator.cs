using System;
using System.Collections;
using System.Collections.Generic;

namespace UnrealEngine.Extension;

public struct PoolArrayEnumerator<T>(T[] array, int length) : IEnumerator<T>, IEnumerator, IDisposable
{
	private int index = 0;

	private T current = default;

	public T Current => current;

	readonly T IEnumerator<T>.Current => current;

	readonly object? IEnumerator.Current => current;

	public bool MoveNext()
	{
		if (index < length)
		{
			current = array[index++];
			return true;
		}
		return false;
	}

	public void Reset()
	{
		index = 0;
	}

	public void Dispose()
	{
	}
}
