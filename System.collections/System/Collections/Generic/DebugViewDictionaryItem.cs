using System.Diagnostics;

namespace System.Collections.Generic;

[DebuggerDisplay("{Value}", Name = "[{Key}]")]
internal readonly struct DebugViewDictionaryItem<TKey, TValue>(KeyValuePair<TKey, TValue> keyValue)
{
	[DebuggerBrowsable(DebuggerBrowsableState.Collapsed)]
	public TKey Key { get; } = keyValue.Key;

	[DebuggerBrowsable(DebuggerBrowsableState.Collapsed)]
	public TValue Value { get; } = keyValue.Value;
}
