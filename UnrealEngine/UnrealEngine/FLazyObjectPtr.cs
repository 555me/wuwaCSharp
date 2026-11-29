using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 28)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.LazyObject)]
[UnrealStructLayout(28, 4, UnrealReflectionPropertyTypeCode.LazyObject, PropertiesSize = 28)]
public struct FLazyObjectPtr : IEqualityOperators<FLazyObjectPtr, FLazyObjectPtr, bool>, IEquatable<FLazyObjectPtr>
{
	[FieldOffset(0)]
	private readonly FWeakObjectPtr WeakObjectPtr = default;

	[FieldOffset(8)]
	private readonly int TagAtLastTest = 0;

	[FieldOffset(12)]
	private readonly FUniqueObjectGuid Guid = default;

	public FLazyObjectPtr()
	{
	}

	public unsafe FLazyObjectPtr(UnrealObject? obj)
	{
		if (obj != null)
		{
			_ = obj._NativePtr;
			fixed (FLazyObjectPtr* lazyObjectPtr = &this)
			{
				Construct(lazyObjectPtr, obj._NativePtr);
			}
		}
	}

	public void Reset()
	{
		this = new FLazyObjectPtr();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly FUniqueObjectGuid GetUniqueID()
	{
		return Guid;
	}

	public unsafe readonly UnrealUObject? Get()
	{
		fixed (FLazyObjectPtr* lazyObjectPtr = &this)
		{
			return BuiltinUtils.GetOrCreateUObjectByNativePointer(Get(lazyObjectPtr));
		}
	}

	public unsafe readonly UnrealUObject? Get(bool bEvenIfPendingKill)
	{
		fixed (FLazyObjectPtr* lazyObjectPtr = &this)
		{
			return BuiltinUtils.GetOrCreateUObjectByNativePointer(Get_bool(lazyObjectPtr, bEvenIfPendingKill));
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool IsValid()
	{
		return Get() != null;
	}

	public readonly bool IsPending()
	{
		if (Get() == null)
		{
			return Guid.Guid.IsValid();
		}
		return false;
	}

	public readonly bool IsNull()
	{
		return !Guid.Guid.IsValid();
	}

	public static bool operator ==(FLazyObjectPtr left, FLazyObjectPtr right)
	{
		return left.Guid == right.Guid;
	}

	public static bool operator !=(FLazyObjectPtr left, FLazyObjectPtr right)
	{
		return !(left == right);
	}

	public readonly bool Equals(FLazyObjectPtr other)
	{
		return Guid == other.Guid;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FLazyObjectPtr other)
		{
			return Equals(other);
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return Guid.GetHashCode();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void Construct(FLazyObjectPtr* LazyObjectPtr, nint UObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern nint Get(FLazyObjectPtr* LazyObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern nint Get_bool(FLazyObjectPtr* LazyObjectPtr, bool bEvenIfPendingKill);
}
