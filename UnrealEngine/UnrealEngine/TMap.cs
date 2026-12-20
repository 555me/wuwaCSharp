#define SHARPHEREAL_ASSERT_ENABLED
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class TMap<K, V> : TMapBase, IDictionary<K, V>, ICollection<KeyValuePair<K, V>>, IEnumerable<KeyValuePair<K, V>>, IEnumerable, IReadOnlyDictionary<K, V>, IReadOnlyCollection<KeyValuePair<K, V>> where K : notnull
{
	public struct Enumerator(TMap<K, V> Map) : IEnumerator<KeyValuePair<K, V>>, IEnumerator, IDisposable
	{
		private int _Index = 0;

		private KeyValuePair<K, V> _Current = default;

		private int _MaxIndex = Map.GetMaxIndex();

		public KeyValuePair<K, V> Current => _Current;

		readonly KeyValuePair<K, V> IEnumerator<KeyValuePair<K, V>>.Current => _Current;

		readonly object IEnumerator.Current => _Current;

		public unsafe bool MoveNext()
		{
			while (_Index < _MaxIndex && !Map.IsValidIndex(_Index))
			{
				_Index++;
			}
			int num = _Index++;
			if (num < _MaxIndex)
			{
				void* keyPtr = FCScriptMapHelperWrapper.GetKeyPtr(Map._NativePtr, num);
				void* valuePtr = FCScriptMapHelperWrapper.GetValuePtr(Map._NativePtr, num);
				_Current = new KeyValuePair<K, V>((keyPtr != null) ? TMap<K, V>.KeyProcessor.Get((nint)keyPtr, 0) : default(K), (valuePtr != null) ? TMap<K, V>.ValueProcessor.Get((nint)valuePtr, 0) : default(V));
				return true;
			}
			return false;
		}

		public void Reset()
		{
			_Index = 0;
			_Current = default;
		}

		public void Dispose()
		{
		}
	}

	public struct KeyCollection(TMap<K, V> Map) : ICollection<K>, IEnumerable<K>, IEnumerable, IReadOnlyCollection<K>
	{
		public struct Enumerator(TMap<K, V> Map) : IEnumerator<K>, IEnumerator, IDisposable
		{
			private int _Index = 0;

			private K? _CurrentKey = default;

			private readonly int _MaxIndex = Map.GetMaxIndex();

			public readonly K Current => _CurrentKey;

			readonly object? IEnumerator.Current => _CurrentKey;

			public void Dispose()
			{
			}

			public unsafe bool MoveNext()
			{
				while (_Index < _MaxIndex && !Map.IsValidIndex(_Index))
				{
					_Index++;
				}
				int num = _Index++;
				if (num < _MaxIndex)
				{
					void* keyPtr = FCScriptMapHelperWrapper.GetKeyPtr(Map._NativePtr, num);
					_CurrentKey = ((keyPtr != null) ? TMap<K, V>.KeyProcessor.Get((nint)keyPtr, 0) : default(K));
					return true;
				}
				return false;
			}

			void IEnumerator.Reset()
			{
				_Index = 0;
				_CurrentKey = default;
			}
		}

		public int Count => Map.Num();

		bool ICollection<K>.IsReadOnly => true;

		public Enumerator GetEnumerator()
		{
			return new Enumerator(Map);
		}

		public unsafe void CopyTo(K[] Array, int ArrayIndex)
		{
			ArgumentNullException.ThrowIfNull(Array, "Array");
			if (ArrayIndex < 0 || ArrayIndex > Array.Length)
			{
				throw new ArgumentOutOfRangeException($"index {ArrayIndex} is out of range");
			}
			if (Array.Length - ArrayIndex < Map.Num())
			{
				throw new ArgumentException("Destination array is not long enough. Check array index and length.");
			}
			int maxIndex = Map.GetMaxIndex();
			for (int i = 0; i < maxIndex; i++)
			{
				if (Map.IsValidIndex(i))
				{
					void* keyPtr = FCScriptMapHelperWrapper.GetKeyPtr(Map._NativePtr, i);
					Array[ArrayIndex++] = ((keyPtr != null) ? TMap<K, V>.KeyProcessor.Get((nint)keyPtr, 0) : default(K));
				}
			}
		}

		void ICollection<K>.Add(K item)
		{
			throw new NotSupportedException();
		}

		void ICollection<K>.Clear()
		{
			throw new NotSupportedException();
		}

		public bool Contains(K item)
		{
			return Map.ContainsKey(item);
		}

		bool ICollection<K>.Remove(K item)
		{
			throw new NotSupportedException();
		}

		IEnumerator<K> IEnumerable<K>.GetEnumerator()
		{
			return GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	public struct ValueCollection(TMap<K, V> Map) : ICollection<V>, IEnumerable<V>, IEnumerable, IReadOnlyCollection<V>
	{
		public struct Enumerator(TMap<K, V> Map) : IEnumerator<V>, IEnumerator, IDisposable
		{
			private int _Index = 0;

			private V? _CurrentValue = default;

			private readonly int _MaxIndex = Map.GetMaxIndex();

			public readonly V Current => _CurrentValue;

			readonly object? IEnumerator.Current => _CurrentValue;

			public void Dispose()
			{
			}

			public unsafe bool MoveNext()
			{
				while (_Index < _MaxIndex && !Map.IsValidIndex(_Index))
				{
					_Index++;
				}
				int num = _Index++;
				if (num < _MaxIndex)
				{
					void* valuePtr = FCScriptMapHelperWrapper.GetValuePtr(Map._NativePtr, num);
					_CurrentValue = ((valuePtr != null) ? TMap<K, V>.ValueProcessor.Get((nint)valuePtr, 0) : default(V));
					return true;
				}
				return false;
			}

			void IEnumerator.Reset()
			{
				_Index = 0;
				_CurrentValue = default;
			}
		}

		public int Count => Map.Num();

		bool ICollection<V>.IsReadOnly => true;

		public Enumerator GetEnumerator()
		{
			return new Enumerator(Map);
		}

		public unsafe void CopyTo(V[] Array, int ArrayIndex)
		{
			ArgumentNullException.ThrowIfNull(Array, "Array");
			if (ArrayIndex < 0 || ArrayIndex > Array.Length)
			{
				throw new ArgumentOutOfRangeException($"index {ArrayIndex} is out of range");
			}
			if (Array.Length - ArrayIndex < Map.Num())
			{
				throw new ArgumentException("Destination array is not long enough. Check array index and length.");
			}
			int maxIndex = Map.GetMaxIndex();
			for (int i = 0; i < maxIndex; i++)
			{
				if (Map.IsValidIndex(i))
				{
					void* valuePtr = FCScriptMapHelperWrapper.GetValuePtr(Map._NativePtr, i);
					Array[ArrayIndex++] = ((valuePtr != null) ? TMap<K, V>.ValueProcessor.Get((nint)valuePtr, 0) : default(V));
				}
			}
		}

		void ICollection<V>.Add(V item)
		{
			throw new NotSupportedException();
		}

		void ICollection<V>.Clear()
		{
			throw new NotSupportedException();
		}

		public bool Contains(V item)
		{
			throw new NotSupportedException();
		}

		bool ICollection<V>.Remove(V item)
		{
			throw new NotSupportedException();
		}

		IEnumerator<V> IEnumerable<V>.GetEnumerator()
		{
			return GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	private static readonly NativeArrayProcessorBase<K> KeyProcessor = NativeArrayProcessorFactory<K>.HashProcessor;

	private static readonly UnrealReflectionPropertyTypeCode KeyInnerPropertyTypeCode = UnrealReflectionPropertyType.GetTypeCode(typeof(K));

	private static readonly NativeArrayProcessorBase<V> ValueProcessor = NativeArrayProcessorFactory<V>.Processor;

	private static readonly UnrealReflectionPropertyTypeCode ValueInnerPropertyTypeCode = UnrealReflectionPropertyType.GetTypeCode(typeof(V));

	public unsafe nint NativeMapPtr => ((FCScriptMapHelperWrapper*)NativePtr)->Map;

	public override bool AllowMoveAssign => true;

	public override bool AllowCopyAssign => true;

	public V this[K Key]
	{
		[return: MaybeNull]
		get
		{
			return Get(Key);
		}
		set
		{
			Add(Key, value);
		}
	}

	public int Count => Num();

	public bool IsReadOnly => false;

	public KeyCollection Keys => new KeyCollection(this);

	ICollection<K> IDictionary<K, V>.Keys => new KeyCollection(this);

	public ValueCollection Values => new ValueCollection(this);

	ICollection<V> IDictionary<K, V>.Values => new ValueCollection(this);

	IEnumerable<K> IReadOnlyDictionary<K, V>.Keys => Keys;

	IEnumerable<V> IReadOnlyDictionary<K, V>.Values => Values;

	public TMap()
	{
		FCScriptMapHelperWrapper.AllocNativeScriptMap(NativePtr);
	}

	public TMap(nint NativeScriptMapPtr, UnrealObject? MemoryOwner)
	{
		SharpherealAssert.Assert(NativeScriptMapPtr != IntPtr.Zero);
		SharpherealAssert.Assert((MemoryOwner == null || MemoryOwner is UnrealUObject || MemoryOwner is UnrealProxyObject { IsNativePtrAllocated: not false }) ? true : false);
		_MemoryOwner = MemoryOwner;
		FCScriptMapHelperWrapper.SetNativeScriptMap(NativePtr, NativeScriptMapPtr, IsNativePtrAllocated);
	}

	public TMap(nint NativeScriptMapPtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativeScriptMapPtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	protected unsafe override nint AllocNativePtr()
	{
		NativeArrayProcessorFactory.AddRef(KeyProcessor);
		NativeArrayProcessorFactory.AddRef(ValueProcessor);
		nint keyInnerUStructPtr = (KeyProcessor.IsStructProxyProcessor ? ((IScriptStructProcessor)KeyProcessor).GetNativeScriptStructPtr().ScriptStructPtr : IntPtr.Zero);
		nint valueInnerUStructPtr = (ValueProcessor.IsStructProxyProcessor ? ((IScriptStructProcessor)ValueProcessor).GetNativeScriptStructPtr().ScriptStructPtr : IntPtr.Zero);
		return (nint)FCScriptMapHelperWrapper.AllocNativeMemory(KeyInnerPropertyTypeCode, keyInnerUStructPtr, KeyProcessor.Size, KeyProcessor.MinAlignment, ValueInnerPropertyTypeCode, valueInnerUStructPtr, ValueProcessor.Size, ValueProcessor.MinAlignment);
	}

	protected override void OnScriptObjectDestruct()
	{
		if (IsNativePtrAllocated)
		{
			base.OnScriptObjectDestruct();
		}
		else
		{
			if (_NativePtr == IntPtr.Zero)
			{
				return;
			}
			try
			{
				DeallocNativePtr();
			}
			catch (Exception ex)
			{
				UnrealLogger.ErrorNoTrace($"Fail to dispose {GetType()} {ex.Message}");
			}
			finally
			{
				_NativePtr = IntPtr.Zero;
			}
		}
	}

	protected override void DeallocNativePtr()
	{
		if (IsNativePtrAllocated && NativeMapPtr != IntPtr.Zero)
		{
			Empty();
		}
		FCScriptMapHelperWrapper.DeallocNativeMemory(_NativePtr);
		NativeArrayProcessorFactory.DecRef(KeyProcessor);
		NativeArrayProcessorFactory.DecRef(ValueProcessor);
	}

	public override void MoveAssign(nint Src)
	{
		if (Src == 0)
		{
			Empty();
		}
		else
		{
			FCScriptMapHelperWrapper.MoveAssign(_NativePtr, Src);
		}
	}

	public override void CopyAssign(nint Src)
	{
		if (Src == 0)
		{
			Empty();
		}
		else
		{
			FCScriptMapHelperWrapper.CopyAssign(_NativePtr, Src);
		}
	}

	public unsafe void Add(K Key, [MaybeNull] V Value)
	{
		ArgumentNullException.ThrowIfNull(Key, "Key");
		bool bRequireToDelete = false;
		bool bRequireToDelete2 = false;
		void* ptr = KeyProcessor.GetElementPtr(ref Key, ref bRequireToDelete);
		if (ptr == null)
		{
			ptr = &Key;
		}
		void* ptr2 = ValueProcessor.GetElementPtr(ref Value, ref bRequireToDelete2);
		if (ptr2 == null)
		{
			ptr2 = &Value;
		}
		FCScriptMapHelperWrapper.Add(_NativePtr, ptr, ptr2);
		if (bRequireToDelete)
		{
			KeyProcessor.DeleteElementPtr(ptr);
		}
		if (bRequireToDelete2)
		{
			ValueProcessor.DeleteElementPtr(ptr2);
		}
	}

	public bool ContainsKey(K Key)
	{
		return Contains(Key);
	}

	public unsafe bool Remove(K Key)
	{
		bool bRequireToDelete = false;
		void* ptr = KeyProcessor.GetElementPtr(ref Key, ref bRequireToDelete);
		if (ptr == null)
		{
			ptr = &Key;
		}
		bool result = FCScriptMapHelperWrapper.Remove(_NativePtr, ptr);
		if (bRequireToDelete)
		{
			KeyProcessor.DeleteElementPtr(ptr);
		}
		return result;
	}

	public unsafe K? GetKey(int Index)
	{
		void* keyPtr = FCScriptMapHelperWrapper.GetKeyPtr(_NativePtr, Index);
		if (keyPtr == null)
		{
			return default;
		}
		return KeyProcessor.Get((nint)keyPtr, 0);
	}

	public unsafe V? GetValue(int Index)
	{
		void* valuePtr = FCScriptMapHelperWrapper.GetValuePtr(_NativePtr, Index);
		if (valuePtr == null)
		{
			return default;
		}
		return ValueProcessor.Get((nint)valuePtr, 0);
	}

	private unsafe void* FindValue(K Key)
	{
		ArgumentNullException.ThrowIfNull(Key, "Key");
		bool bRequireToDelete = false;
		void* ptr = KeyProcessor.GetElementPtr(ref Key, ref bRequireToDelete);
		if (ptr == null)
		{
			ptr = &Key;
		}
		void* result = FCScriptMapHelperWrapper.FindValue(_NativePtr, ptr);
		if (bRequireToDelete)
		{
			KeyProcessor.DeleteElementPtr(ptr);
		}
		return result;
	}

	public unsafe V? Get(K Key)
	{
		void* ptr = FindValue(Key);
		if (ptr == null)
		{
			throw new KeyNotFoundException(Key.ToString());
		}
		return ValueProcessor.Get((nint)ptr, 0);
	}

	public unsafe bool TryGetValue(K Key, [MaybeNullWhen(false)] out V Value)
	{
		void* ptr = FindValue(Key);
		if (ptr == null)
		{
			Value = default;
			return false;
		}
		Value = ValueProcessor.Get((nint)ptr, 0);
		return true;
	}

	public V? GetValueOrDefault(K Key)
	{
		if (!TryGetValue(Key, out var Value))
		{
			return default;
		}
		return Value;
	}

	public unsafe bool Contains(K Key)
	{
		return FindValue(Key) != null;
	}

	public int Num()
	{
		return FCScriptMapHelperWrapper.Num(_NativePtr);
	}

	public int GetMaxIndex()
	{
		return FCScriptMapHelperWrapper.GetMaxIndex(_NativePtr);
	}

	public bool IsValidIndex(int Index)
	{
		return FCScriptMapHelperWrapper.IsValidIndex(_NativePtr, Index);
	}

	public void Empty(int Slack = 0)
	{
		FCScriptMapHelperWrapper.Empty(_NativePtr, Slack);
	}

	public override void CopyTo(nint DestPtr)
	{
		FCScriptMapHelperWrapper.CopyTo(DestPtr, NativePtr);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator<KeyValuePair<K, V>> IEnumerable<KeyValuePair<K, V>>.GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(this);
	}

	public void Add(KeyValuePair<K, V> Item)
	{
		Add(Item.Key, Item.Value);
	}

	public override void Clear()
	{
		Empty();
	}

	public bool Contains(KeyValuePair<K, V> Item)
	{
		if (TryGetValue(Item.Key, out var Value))
		{
			return EqualityComparer<V>.Default.Equals(Value, Item.Value);
		}
		return false;
	}

	public unsafe void CopyTo(KeyValuePair<K, V>[] Array, int ArrayIndex)
	{
		ArgumentNullException.ThrowIfNull(Array, "Array");
		if (ArrayIndex < 0 || ArrayIndex > Array.Length)
		{
			throw new ArgumentOutOfRangeException($"index {ArrayIndex} is out of range");
		}
		if (Array.Length - ArrayIndex < Num())
		{
			throw new ArgumentException("Destination array is not long enough. Check array index and length.");
		}
		int maxIndex = GetMaxIndex();
		for (int i = 0; i < maxIndex; i++)
		{
			if (IsValidIndex(i))
			{
				void* keyPtr = FCScriptMapHelperWrapper.GetKeyPtr(_NativePtr, i);
				void* valuePtr = FCScriptMapHelperWrapper.GetValuePtr(_NativePtr, i);
				Array[ArrayIndex++] = new KeyValuePair<K, V>((keyPtr != null) ? KeyProcessor.Get((nint)keyPtr, 0) : default(K), (valuePtr != null) ? ValueProcessor.Get((nint)valuePtr, 0) : default(V));
			}
		}
	}

	public bool Remove(KeyValuePair<K, V> Item)
	{
		if (TryGetValue(Item.Key, out var Value) && EqualityComparer<V>.Default.Equals(Value, Item.Value))
		{
			return Remove(Item.Key);
		}
		return false;
	}
}
