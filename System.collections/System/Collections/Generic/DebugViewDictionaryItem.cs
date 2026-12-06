using System.Diagnostics;

namespace System.Collections.Generic;

[DebuggerDisplay("{Value}", Name = "[{Key}]")]
internal readonly struct DebugViewDictionaryItem<TKey, TValue>(TKey key, TValue value)
{
	[DebuggerBrowsable(DebuggerBrowsableState.Collapsed)]
	public TKey Key { get; } = key;

	[DebuggerBrowsable(DebuggerBrowsableState.Collapsed)]
	public TValue Value { get; } = value;
}
