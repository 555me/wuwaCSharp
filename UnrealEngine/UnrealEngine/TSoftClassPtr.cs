using System;
using System.Numerics;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.SoftClass, PropertiesSize = 48)]
public class TSoftClassPtr<T> : FSoftObjectPtr, IEqualityOperators<TSoftClassPtr<T>, TSoftClassPtr<T>, bool>, IEquatable<TSoftClassPtr<T>>, IUnrealStructProxyForward<TSoftClassPtr<T>, FSoftObjectPtr>, IUnrealStructProxy<TSoftClassPtr<T>> where T : UnrealUObject, IUnrealUObject
{
	public TSoftClassPtr()
	{
	}

	public TSoftClassPtr(nint OtherNativePtr, bool bWithMoveAssign = false, bool bWithCopyAssignIfCannotMove = true)
		: base(OtherNativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public TSoftClassPtr(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public TSoftClassPtr(UClassStackOnlyPtr Class)
		: base(Class)
	{
	}

	public TSoftClassPtr(string ClassPath)
		: base(ClassPath)
	{
	}

	public TSoftClassPtr(FSoftClassPath ClassPath)
		: base(ClassPath)
	{
	}

	public TSoftClassPtr(FSoftObjectPtr SoftObjectPtr)
		: base(SoftObjectPtr.NativePtr)
	{
	}

	public new UClassStackOnlyPtr Get()
	{
		return GetNativePtr();
	}

	public TSoftClassPtr<S> As<S>() where S : UObject
	{
		return new TSoftClassPtr<S>(this);
	}

	public TSoftClassPtr<S> Cast<S>() where S : T
	{
		return new TSoftClassPtr<S>(this);
	}

	public static bool operator ==(TSoftClassPtr<T>? Left, TSoftClassPtr<T>? Right)
	{
		return (FSoftObjectPtr?)Left == (FSoftObjectPtr?)Right;
	}

	public static bool operator !=(TSoftClassPtr<T>? Left, TSoftClassPtr<T>? Right)
	{
		return (FSoftObjectPtr?)Left != (FSoftObjectPtr?)Right;
	}

	public bool Equals(TSoftClassPtr<T>? Other)
	{
		return (FSoftObjectPtr?)this == (FSoftObjectPtr?)Other;
	}

	public override bool Equals(object? Obj)
	{
		if (Obj is TSoftClassPtr<T> other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public new static TSoftClassPtr<T> Create(nint Src)
	{
		return new TSoftClassPtr<T>(Src);
	}

	public new static TSoftClassPtr<T> Create(nint Src, UnrealObject? MemoryOwner)
	{
		return new TSoftClassPtr<T>(Src, MemoryOwner);
	}

	static int IUnrealStructProxy<TSoftClassPtr<T>>.get_Size()
	{
		return FSoftObjectPtr.Size;
	}

	static int IUnrealStructProxy<TSoftClassPtr<T>>.get_MinAlignment()
	{
		return FSoftObjectPtr.MinAlignment;
	}

	static void IUnrealStructProxy<TSoftClassPtr<T>>.NativeConstruct(nint Pointer, int ArrDim = 1)
	{
		FSoftObjectPtr.NativeConstruct(Pointer, ArrDim);
	}

	static void IUnrealStructProxy<TSoftClassPtr<T>>.NativeDestruct(nint Pointer, int ArrDim = 1)
	{
		FSoftObjectPtr.NativeDestruct(Pointer, ArrDim);
	}

	static void IUnrealStructProxy<TSoftClassPtr<T>>.NativeCopy(nint Dest, nint Src, int ArrDim = 1)
	{
		FSoftObjectPtr.NativeCopy(Dest, Src, ArrDim);
	}

	static int IUnrealStructProxy<TSoftClassPtr<T>>.NativeFindIndex(nint Pointer, int ArrDim, nint Value)
	{
		return FSoftObjectPtr.NativeFindIndex(Pointer, ArrDim, Value);
	}
}
