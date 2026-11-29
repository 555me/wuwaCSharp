using System;
using System.Collections.Generic;

public class ObjectPool<T> where T : ObjectBase
{
	private readonly List<T> PoolInternal = new List<T>();

	public T Spawn(Func<int, int, T> ctor)
	{
		if (PoolInternal.Count == 0)
		{
			throw new InvalidOperationException("Pool is empty");
		}
		T result = PoolInternal[PoolInternal.Count - 1];
		PoolInternal.RemoveAt(PoolInternal.Count - 1);
		return result;
	}

	public void DeSpawn(T obj)
	{
		PoolInternal.Add(obj);
	}

	public bool IsEmpty()
	{
		return PoolInternal.Count == 0;
	}
}
