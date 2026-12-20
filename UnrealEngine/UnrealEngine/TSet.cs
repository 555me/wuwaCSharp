#define SHARPHEREAL_ASSERT_ENABLED
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class TSet<T> : TSetBase, ISet<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlySet<T>, IReadOnlyCollection<T> where T : notnull
{
	public struct Enumerator(TSet<T> Set) : IEnumerator<T>, IEnumerator, IDisposable
	{
		private int _Index = 0;

		private T _Current = default;

		private int _MaxIndex = Set.GetMaxIndex();

		public T Current => _Current;

		readonly T IEnumerator<T>.Current => _Current;

		readonly object? IEnumerator.Current => _Current;

		public unsafe bool MoveNext()
		{
			while (_Index < _MaxIndex && !Set.IsValidIndex(_Index))
			{
				_Index++;
			}
			int num = _Index++;
			if (num < _MaxIndex)
			{
				void* elementPtr = FCScriptSetHelperWrapper.GetElementPtr(Set._NativePtr, num);
				_Current = ((elementPtr != null) ? TSet<T>.Processor.Get((nint)elementPtr, 0) : default(T));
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

	private static readonly NativeArrayProcessorBase<T> Processor = NativeArrayProcessorFactory<T>.HashProcessor;

	private static readonly UnrealReflectionPropertyTypeCode InnerPropertyTypeCode = UnrealReflectionPropertyType.GetTypeCode(typeof(T));

	public unsafe nint NativeSetPtr => ((FCScriptSetHelperWrapper*)NativePtr)->Set;

	public override bool AllowMoveAssign => true;

	public override bool AllowCopyAssign => true;

	public int Count => Num();

	public bool IsReadOnly => false;

	public TSet()
	{
		FCScriptSetHelperWrapper.AllocNativeScriptSet(NativePtr);
	}

	public TSet(nint NativeScriptSetPtr, UnrealObject? MemoryOwner)
	{
		SharpherealAssert.Assert(NativeScriptSetPtr != IntPtr.Zero);
		SharpherealAssert.Assert((MemoryOwner == null || MemoryOwner is UnrealUObject || MemoryOwner is UnrealProxyObject { IsNativePtrAllocated: not false }) ? true : false);
		_MemoryOwner = MemoryOwner;
		FCScriptSetHelperWrapper.SetNativeScriptSet(NativePtr, NativeScriptSetPtr, IsNativePtrAllocated);
	}

	public TSet(nint NativeScriptSetPtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativeScriptSetPtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	protected unsafe override nint AllocNativePtr()
	{
		NativeArrayProcessorFactory.AddRef(Processor);
		nint innerUStructPtr = (Processor.IsStructProxyProcessor ? ((IScriptStructProcessor)Processor).GetNativeScriptStructPtr().ScriptStructPtr : IntPtr.Zero);
		return (nint)FCScriptSetHelperWrapper.AllocNativeMemory(InnerPropertyTypeCode, innerUStructPtr, Processor.Size, Processor.MinAlignment);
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
		if (IsNativePtrAllocated && NativeSetPtr != IntPtr.Zero)
		{
			Empty();
		}
		FCScriptSetHelperWrapper.DeallocNativeMemory(_NativePtr);
		NativeArrayProcessorFactory.DecRef(Processor);
	}

	public override void MoveAssign(nint Src)
	{
		FCScriptSetHelperWrapper.MoveAssign(_NativePtr, Src);
	}

	public override void CopyAssign(nint Src)
	{
		FCScriptSetHelperWrapper.CopyAssign(_NativePtr, Src);
	}

	public unsafe bool Add(T Value)
	{
		bool bRequireToDelete = false;
		void* ptr = Processor.GetElementPtr(ref Value, ref bRequireToDelete);
		if (ptr == null)
		{
			ptr = &Value;
		}
		int num = Num();
		FCScriptSetHelperWrapper.Add(_NativePtr, ptr);
		if (bRequireToDelete)
		{
			Processor.DeleteElementPtr(ptr);
		}
		return num != Num();
	}

	public unsafe bool Remove(T Value)
	{
		bool bRequireToDelete = false;
		void* ptr = Processor.GetElementPtr(ref Value, ref bRequireToDelete);
		if (ptr == null)
		{
			ptr = &Value;
		}
		bool result = FCScriptSetHelperWrapper.Remove(_NativePtr, ptr);
		if (bRequireToDelete)
		{
			Processor.DeleteElementPtr(ptr);
		}
		return result;
	}

	public unsafe bool Contains(T Value)
	{
		bool bRequireToDelete = false;
		void* ptr = Processor.GetElementPtr(ref Value, ref bRequireToDelete);
		if (ptr == null)
		{
			ptr = &Value;
		}
		bool result = FCScriptSetHelperWrapper.FindIndex(_NativePtr, ptr) != -1;
		if (bRequireToDelete)
		{
			Processor.DeleteElementPtr(ptr);
		}
		return result;
	}

	public int Num()
	{
		return FCScriptSetHelperWrapper.Num(_NativePtr);
	}

	public void Empty(int Slack = 0)
	{
		FCScriptSetHelperWrapper.Empty(_NativePtr, Slack);
	}

	public bool IsValidIndex(int Index)
	{
		return FCScriptSetHelperWrapper.IsValidIndex(_NativePtr, Index);
	}

	public int GetMaxIndex()
	{
		return FCScriptSetHelperWrapper.GetMaxIndex(_NativePtr);
	}

	public unsafe T? GetElement(int Index)
	{
		void* elementPtr = FCScriptSetHelperWrapper.GetElementPtr(_NativePtr, Index);
		if (elementPtr == null)
		{
			return default;
		}
		return Processor.Get((nint)elementPtr, 0);
	}

	public override void CopyTo(nint DestScriptSetPtr)
	{
		FCScriptSetHelperWrapper.CopyTo(DestScriptSetPtr, NativePtr);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(this);
	}

	public void ExceptWith(IEnumerable<T> Other)
	{
		ArgumentNullException.ThrowIfNull(Other, "Other");
		if (Count == 0)
		{
			return;
		}
		if (Other == this)
		{
			Clear();
			return;
		}
		foreach (T item in Other)
		{
			Remove(item);
		}
	}

	public void IntersectWith(IEnumerable<T> Other)
	{
		ArgumentNullException.ThrowIfNull(Other, "Other");
		if (Num() == 0 || Other == this)
		{
			return;
		}
		if (Other is ICollection<T> { Count: 0 })
		{
			Empty();
			return;
		}
		List<T> list = new List<T>();
		foreach (T item in Other)
		{
			if (Contains(item))
			{
				list.Add(item);
			}
		}
		Empty();
		foreach (T item2 in list)
		{
			Add(item2);
		}
	}

	public bool IsProperSubsetOf(IEnumerable<T> Other)
	{
		ArgumentNullException.ThrowIfNull(Other, "Other");
		if (Other == this)
		{
			return false;
		}
		if (Other is ICollection<T> collection)
		{
			if (collection.Count <= Num())
			{
				return false;
			}
			if (Num() == 0)
			{
				return true;
			}
		}
		ISet<T> set = (Other as ISet<T>) ?? Other.ToHashSet();
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				if (!set.Contains(current))
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool IsProperSupersetOf(IEnumerable<T> Other)
	{
		ArgumentNullException.ThrowIfNull(Other, "Other");
		if (Num() == 0 || this == Other)
		{
			return false;
		}
		if (Other is ICollection<T> { Count: 0 })
		{
			return true;
		}
		ISet<T> set = (Other as ISet<T>) ?? Other.ToHashSet();
		if (set.Count >= Num())
		{
			return false;
		}
		foreach (T item in set)
		{
			if (!Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsSubsetOf(IEnumerable<T> Other)
	{
		ArgumentNullException.ThrowIfNull(Other, "Other");
		if (Num() == 0 || Other == this)
		{
			return true;
		}
		if (Other is ICollection<T> collection && Num() > collection.Count)
		{
			return false;
		}
		ISet<T> set = (Other as ISet<T>) ?? Other.ToHashSet();
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				if (!set.Contains(current))
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool IsSupersetOf(IEnumerable<T> Other)
	{
		ArgumentNullException.ThrowIfNull(Other, "Other");
		if (Other == this)
		{
			return true;
		}
		if (Other is ICollection<T> collection)
		{
			if (collection.Count == 0)
			{
				return true;
			}
			if (Other is ISet<T> set && set.Count > Num())
			{
				return false;
			}
		}
		foreach (T item in Other)
		{
			if (!Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	public bool Overlaps(IEnumerable<T> Other)
	{
		ArgumentNullException.ThrowIfNull(Other, "Other");
		if (Num() == 0)
		{
			return false;
		}
		if (Other == this)
		{
			return true;
		}
		foreach (T item in Other)
		{
			if (Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool SetEquals(IEnumerable<T> Other)
	{
		ArgumentNullException.ThrowIfNull(Other, "Other");
		if (Other == this)
		{
			return true;
		}
		if (Other is ICollection<T> collection)
		{
			if (Num() == 0)
			{
				return collection.Count == 0;
			}
			if (Other is ISet<T> set && Num() != set.Count)
			{
				return false;
			}
			if (Num() > collection.Count)
			{
				return false;
			}
		}
		foreach (T item in Other)
		{
			if (!Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	public void SymmetricExceptWith(IEnumerable<T> Other)
	{
		ArgumentNullException.ThrowIfNull(Other, "Other");
		if (Num() == 0)
		{
			UnionWith(Other);
			return;
		}
		if (Other == this)
		{
			Empty();
			return;
		}
		HashSet<T> hashSet = new HashSet<T>();
		HashSet<T> hashSet2 = new HashSet<T>();
		foreach (T item in Other)
		{
			if (Contains(item))
			{
				hashSet.Add(item);
			}
			else
			{
				hashSet2.Add(item);
			}
		}
		foreach (T item2 in hashSet)
		{
			Remove(item2);
		}
		foreach (T item3 in hashSet2)
		{
			Add(item3);
		}
	}

	public void UnionWith(IEnumerable<T> Other)
	{
		ArgumentNullException.ThrowIfNull(Other, "Other");
		foreach (T item in Other)
		{
			Add(item);
		}
	}

	void ICollection<T>.Add(T Item)
	{
		Add(Item);
	}

	public override void Clear()
	{
		Empty();
	}

	public void CopyTo(T[] Array, int ArrayIndex)
	{
		ArgumentNullException.ThrowIfNull(Array, "Array");
		if (ArrayIndex < 0)
		{
			throw new ArgumentOutOfRangeException("ArrayIndex", "arrayIndex cannot be negative");
		}
		if (Array.Length - ArrayIndex < Count)
		{
			throw new ArgumentException("Destination array is not long enough. Check array index and length.");
		}
		int num = ArrayIndex;
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			T current = enumerator.Current;
			Array[num++] = current;
		}
	}
}
