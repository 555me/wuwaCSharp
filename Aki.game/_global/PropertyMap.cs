using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Extension;

public class PropertyMap<TK, TV> : IEnumerable<KeyValuePair<TK, TV>>, IEnumerable where TK : notnull
{
	private readonly Dictionary<TK, PropertyEntry<TV>> Entries = new Dictionary<TK, PropertyEntry<TV>>();

	public int Count
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return Entries.Count;
		}
	}

	public TV this[TK key]
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return Get(key);
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
			Set(key, value);
		}
	}

	public IEnumerable<TK> Keys => Entries.Keys;

	public IEnumerable<TV> Values
	{
		get
		{
			foreach (KeyValuePair<TK, PropertyEntry<TV>> entry in Entries)
			{
				yield return entry.Value.Value;
			}
		}
	}

	public PropertyMap<TK, TV> Add(TK key, TV value)
	{
		return Set(key, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public PropertyMap<TK, TV> Set(TK key, TV value)
	{
		ref PropertyEntry<TV> valueRefOrNullRef = ref CollectionsMarshal.GetValueRefOrNullRef(Entries, key);
		if (!Unsafe.IsNullRef(in valueRefOrNullRef))
		{
			if (EqualityComparer<TV>.Default.Equals(valueRefOrNullRef.Value, value))
			{
				return this;
			}
			valueRefOrNullRef.Value = value;
			valueRefOrNullRef.IsDirty = true;
		}
		else
		{
			Entries[key] = new PropertyEntry<TV>(value, IsDirty: true);
		}
		return this;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public TV Get(TK key)
	{
		ref PropertyEntry<TV> valueRefOrNullRef = ref CollectionsMarshal.GetValueRefOrNullRef(Entries, key);
		valueRefOrNullRef.IsDirty = false;
		return valueRefOrNullRef.Value;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public TV TryGet(TK key, TV defaultValue = default(TV), bool flushDirty = true)
	{
		ref PropertyEntry<TV> valueRefOrNullRef = ref CollectionsMarshal.GetValueRefOrNullRef(Entries, key);
		if (Unsafe.IsNullRef(in valueRefOrNullRef))
		{
			return defaultValue;
		}
		if (flushDirty && valueRefOrNullRef.IsDirty)
		{
			valueRefOrNullRef.IsDirty = false;
		}
		return valueRefOrNullRef.Value;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void CleanDirty(TK key)
	{
		ref PropertyEntry<TV> valueRefOrNullRef = ref CollectionsMarshal.GetValueRefOrNullRef(Entries, key);
		if (!Unsafe.IsNullRef(in valueRefOrNullRef) && valueRefOrNullRef.IsDirty)
		{
			valueRefOrNullRef.IsDirty = false;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetDirty(TK key)
	{
		ref PropertyEntry<TV> valueRefOrNullRef = ref CollectionsMarshal.GetValueRefOrNullRef(Entries, key);
		if (!Unsafe.IsNullRef(in valueRefOrNullRef) && !valueRefOrNullRef.IsDirty)
		{
			valueRefOrNullRef.IsDirty = true;
		}
	}

	public void SetAllDirty()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		PoolArray<TK> val = PoolArrayExtensions.ToPoolArray<TK>((IEnumerable<TK>)Entries.Keys);
		try
		{
			PoolArrayEnumerator<TK> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					TK current = enumerator.Current;
					ref PropertyEntry<TV> valueRefOrNullRef = ref CollectionsMarshal.GetValueRefOrNullRef(Entries, current);
					if (!valueRefOrNullRef.IsDirty)
					{
						valueRefOrNullRef.IsDirty = true;
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		finally
		{
			((IDisposable)val/*cast due to constrained. prefix*/).Dispose();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool IsDirty(TK key)
	{
		if (Entries.TryGetValue(key, out var value))
		{
			return value.IsDirty;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool Remove(TK key)
	{
		return Entries.Remove(key);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Clear()
	{
		Entries.Clear();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool ContainsKey(TK key)
	{
		return Entries.ContainsKey(key);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool TryGetValue(TK key, out TV? value)
	{
		if (Entries.TryGetValue(key, out var value2))
		{
			value = value2.Value;
			return true;
		}
		value = default;
		return false;
	}

	public IEnumerator<KeyValuePair<TK, TV>> GetEnumerator()
	{
		foreach (KeyValuePair<TK, PropertyEntry<TV>> entry in Entries)
		{
			yield return new KeyValuePair<TK, TV>(entry.Key, entry.Value.Value);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
