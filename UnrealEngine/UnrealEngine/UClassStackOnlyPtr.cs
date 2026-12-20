using System;
using UnrealEngine.Utils;

namespace UnrealEngine;

public struct UClassStackOnlyPtr : IEquatable<UClassStackOnlyPtr>
{
	public nint _NativePtr;

	public nint NativePtr => _NativePtr;

	public int ObjectIndex => UClass.GetObjectIndex(this);

	public int ObjectSerialNumber => UClass.GetObjectSerialNumber(this);

	public UClassStackOnlyPtr(nint NativePtr)
	{
		_NativePtr = NativePtr;
	}

	public static implicit operator UClassStackOnlyPtr(nint Ptr)
	{
		return new UClassStackOnlyPtr(Ptr);
	}

	public bool Equals(UClassStackOnlyPtr Other)
	{
		return this == Other;
	}

	public override int GetHashCode()
	{
		return ((IntPtr)_NativePtr).GetHashCode();
	}

	public static bool operator ==(UClassStackOnlyPtr Left, UClassStackOnlyPtr Right)
	{
		return Left._NativePtr == Right._NativePtr;
	}

	public static bool operator !=(UClassStackOnlyPtr Left, UClassStackOnlyPtr Right)
	{
		return Left._NativePtr != Right._NativePtr;
	}

	public bool IsValid()
	{
		if (_NativePtr != IntPtr.Zero)
		{
			return UClass.IsValid(this);
		}
		return false;
	}

	public bool IsChildOf(UClassStackOnlyPtr B)
	{
		return UClass.IsChildOf(this, B);
	}

	public bool IsA(UClassStackOnlyPtr B)
	{
		return UClass.IsA(this, B);
	}

	public FName GetFName()
	{
		return UClass.GetFName(this);
	}

	public string GetName()
	{
		return UClass.GetName(this);
	}

	public string GetPathName()
	{
		return UClass.GetPathName(this);
	}

	public UClassStackOnlyPtr GetClass()
	{
		return UClass.GetClass(this);
	}

	public UClass? ToUClass()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UClass>(_NativePtr);
	}

	public UnrealUObject? GetDefaultObject(bool bCreateIfNeeded = true)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer(UnrealReflectionUtils.GetDefaultObject(this, bCreateIfNeeded));
	}

	public override string ToString()
	{
		if (!IsValid())
		{
			return "InvalidClass";
		}
		return GetName();
	}
}
