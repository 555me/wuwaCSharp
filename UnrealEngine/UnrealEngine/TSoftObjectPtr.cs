using System;
using System.Numerics;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.SoftObject, PropertiesSize = 48)]
public class TSoftObjectPtr<T> : FSoftObjectPtr, IEqualityOperators<TSoftObjectPtr<T>, TSoftObjectPtr<T>, bool>, IEquatable<TSoftObjectPtr<T>>, IUnrealStructProxyForward<TSoftObjectPtr<T>, FSoftObjectPtr>, IUnrealStructProxy<TSoftObjectPtr<T>> where T : UnrealUObject
{
	public TSoftObjectPtr()
	{
	}

	public TSoftObjectPtr(nint OtherNativePtr, bool bWithMoveAssign = false, bool bWithCopyAssignIfCannotMove = true)
		: base(OtherNativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public TSoftObjectPtr(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public TSoftObjectPtr(UnrealUObject? Object)
		: base(Object)
	{
	}

	public TSoftObjectPtr(string ObjectPath)
		: base(ObjectPath)
	{
	}

	public TSoftObjectPtr(FSoftObjectPath ObjectPath)
		: base(ObjectPath)
	{
	}

	public TSoftObjectPtr(FSoftObjectPtr SoftObjectPtr)
		: base(SoftObjectPtr.NativePtr)
	{
	}

	public new T? Get()
	{
		return base.Get() as T;
	}

	public TSoftObjectPtr<S> As<S>() where S : UObject
	{
		return new TSoftObjectPtr<S>(this);
	}

	public TSoftObjectPtr<S> Cast<S>() where S : T
	{
		return new TSoftObjectPtr<S>(this);
	}

	public static bool operator ==(TSoftObjectPtr<T>? Left, TSoftObjectPtr<T>? Right)
	{
		return (FSoftObjectPtr?)Left == (FSoftObjectPtr?)Right;
	}

	public static bool operator !=(TSoftObjectPtr<T>? Left, TSoftObjectPtr<T>? Right)
	{
		return (FSoftObjectPtr?)Left != (FSoftObjectPtr?)Right;
	}

	public bool Equals(TSoftObjectPtr<T>? Other)
	{
		return (FSoftObjectPtr?)this == (FSoftObjectPtr?)Other;
	}

	public override bool Equals(object? Obj)
	{
		if (Obj is TSoftObjectPtr<T> other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public new static TSoftObjectPtr<T> Create(nint Src)
	{
		return new TSoftObjectPtr<T>(Src);
	}

	public new static TSoftObjectPtr<T> Create(nint Src, UnrealObject? MemoryOwner)
	{
		return new TSoftObjectPtr<T>(Src, MemoryOwner);
	}

	static int IUnrealStructProxy<TSoftObjectPtr<T>>.get_Size()
	{
		return FSoftObjectPtr.Size;
	}

	static int IUnrealStructProxy<TSoftObjectPtr<T>>.get_MinAlignment()
	{
		return FSoftObjectPtr.MinAlignment;
	}

	static void IUnrealStructProxy<TSoftObjectPtr<T>>.NativeConstruct(nint Pointer, int ArrDim = 1)
	{
		FSoftObjectPtr.NativeConstruct(Pointer, ArrDim);
	}

	static void IUnrealStructProxy<TSoftObjectPtr<T>>.NativeDestruct(nint Pointer, int ArrDim = 1)
	{
		FSoftObjectPtr.NativeDestruct(Pointer, ArrDim);
	}

	static void IUnrealStructProxy<TSoftObjectPtr<T>>.NativeCopy(nint Dest, nint Src, int ArrDim = 1)
	{
		FSoftObjectPtr.NativeCopy(Dest, Src, ArrDim);
	}

	static int IUnrealStructProxy<TSoftObjectPtr<T>>.NativeFindIndex(nint Pointer, int ArrDim, nint Value)
	{
		return FSoftObjectPtr.NativeFindIndex(Pointer, ArrDim, Value);
	}
}
