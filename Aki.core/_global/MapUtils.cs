using System;
using System.Collections.Generic;
using UnrealEngine;

public static class MapUtils
{
	[Obsolete]
	public static void ForEach<TKey, TValue>(TMap<TKey, TValue> map, Action<TKey, TValue> lambda)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<TKey, TValue> enumerator = map.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<TKey, TValue> current = enumerator.Current;
				lambda(current.Key, current.Value);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}
}
