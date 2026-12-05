using System.Collections.Generic;
using System.Diagnostics;

namespace System.Collections.Concurrent;

internal sealed class IDictionaryDebugView<TKey, TValue>
{
	private readonly IDictionary<TKey, TValue> _dictionary;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public DebugViewDictionaryItem<TKey, TValue>[] Items
	{
		get
		{
			KeyValuePair<TKey, TValue>[] array = new KeyValuePair<TKey, TValue>[_dictionary.Count];
			_dictionary.CopyTo(array, 0);
			DebugViewDictionaryItem<TKey, TValue>[] array2 = new DebugViewDictionaryItem<TKey, TValue>[array.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = new DebugViewDictionaryItem<TKey, TValue>(array[i]);
			}
			return array2;
		}
	}

	public IDictionaryDebugView(IDictionary<TKey, TValue> dictionary)
	{
		if (dictionary == null)
		{
			ThrowHelper.ThrowArgumentNullException("dictionary");
		}
		_dictionary = dictionary;
	}
}
