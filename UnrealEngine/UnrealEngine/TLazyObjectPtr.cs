using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.LazyObject)]
[UnrealStructLayout(28, 4, UnrealReflectionPropertyTypeCode.LazyObject, PropertiesSize = 28)]
public struct TLazyObjectPtr<T> : IEqualityOperators<TLazyObjectPtr<T>, TLazyObjectPtr<T>, bool>, IEquatable<TLazyObjectPtr<T>> where T : UnrealUObject, IUnrealUObject
{
	private FLazyObjectPtr LazyObjectPtr;

	public TLazyObjectPtr()
	{
		LazyObjectPtr = default;
	}

	public TLazyObjectPtr(T? obj)
	{
		LazyObjectPtr = new FLazyObjectPtr(obj);
	}

	public TLazyObjectPtr(in FLazyObjectPtr lazyObjectPtr)
	{
		LazyObjectPtr = lazyObjectPtr;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public FUniqueObjectGuid GetUniqueID()
	{
		return LazyObjectPtr.GetUniqueID();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T? Get()
	{
		return (T)LazyObjectPtr.Get();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool IsValid()
	{
		return Get() != null;
	}

	public static bool operator ==(TLazyObjectPtr<T> left, TLazyObjectPtr<T> right)
	{
		return left.LazyObjectPtr == right.LazyObjectPtr;
	}

	public static bool operator !=(TLazyObjectPtr<T> left, TLazyObjectPtr<T> right)
	{
		return left.LazyObjectPtr != right.LazyObjectPtr;
	}

	public bool Equals(TLazyObjectPtr<T> other)
	{
		return LazyObjectPtr.Equals(other.LazyObjectPtr);
	}

	public override bool Equals(object? obj)
	{
		if (obj is TLazyObjectPtr<T> other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return LazyObjectPtr.GetHashCode();
	}

	public static implicit operator TLazyObjectPtr<T>(in T? obj)
	{
		return new TLazyObjectPtr<T>(obj);
	}

	public static implicit operator TLazyObjectPtr<T>(in FLazyObjectPtr lazyObjectPtr)
	{
		return new TLazyObjectPtr<T>(in lazyObjectPtr);
	}

	public static implicit operator FLazyObjectPtr(in TLazyObjectPtr<T> lazyObjectPtr)
	{
		return lazyObjectPtr.LazyObjectPtr;
	}
}
