using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.WeakObject)]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.WeakObject, PropertiesSize = 8)]
public struct FWeakObjectPtr : IEqualityOperators<FWeakObjectPtr, FWeakObjectPtr, bool>, IEquatable<FWeakObjectPtr>
{
	internal int ObjectIndex;

	internal int ObjectSerialNumber;

	public FWeakObjectPtr(int InObjectIndex = -1, int InObjectSerialNumber = 0)
	{
		ObjectIndex = InObjectIndex;
		ObjectSerialNumber = InObjectSerialNumber;
	}

	public FWeakObjectPtr(UnrealUObject? Object)
	{
		ObjectIndex = 0;
		ObjectSerialNumber = 0;
		if (Object != null && Object.IsValid())
		{
			BuiltinUtils.GetUObjectIndexAndSerialNumber(Object._NativePtr, out ObjectIndex, out ObjectSerialNumber);
		}
		else
		{
			Reset();
		}
	}

	public FWeakObjectPtr(UClassStackOnlyPtr ClassPtr)
	{
		ObjectIndex = 0;
		ObjectSerialNumber = 0;
		if (ClassPtr._NativePtr != IntPtr.Zero && ClassPtr.IsValid())
		{
			BuiltinUtils.GetClassIndexAndSerialNumber(ClassPtr, out ObjectIndex, out ObjectSerialNumber);
		}
		else
		{
			Reset();
		}
	}

	public void Reset()
	{
		ObjectIndex = -1;
		ObjectSerialNumber = 0;
	}

	public unsafe readonly bool IsValid(bool bEvenIfPendingKill = false, bool bThreadsafeTest = false)
	{
		if (ObjectIndex < 0 || ObjectSerialNumber == 0)
		{
			return false;
		}
		fixed (FWeakObjectPtr* ptr = &this)
		{
			return Internal_IsValid(ptr, bEvenIfPendingKill, bThreadsafeTest);
		}
	}

	public readonly UnrealUObject? Get()
	{
		return BuiltinUtils.GetOrCreateUObjectByIndexAndSerialNumberInternal(ObjectIndex, ObjectSerialNumber);
	}

	public readonly nint GetNativePtr()
	{
		return BuiltinUtils.GetNativePtrByIndexAndSerialNumberInternal(ObjectIndex, ObjectSerialNumber);
	}

	public readonly string GetName()
	{
		return UObjectGlobals.GetName(GetNativePtr());
	}

	public readonly FName GetFName()
	{
		return UObjectGlobals.GetFName(GetNativePtr());
	}

	public static bool operator ==(FWeakObjectPtr left, FWeakObjectPtr right)
	{
		if (left.ObjectIndex == right.ObjectIndex)
		{
			return left.ObjectSerialNumber == right.ObjectSerialNumber;
		}
		return false;
	}

	public static bool operator !=(FWeakObjectPtr left, FWeakObjectPtr right)
	{
		return !(left == right);
	}

	public readonly bool Equals(FWeakObjectPtr other)
	{
		if (ObjectIndex == other.ObjectIndex)
		{
			return ObjectSerialNumber == other.ObjectSerialNumber;
		}
		return false;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FWeakObjectPtr other)
		{
			return Equals(other);
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(ObjectIndex, ObjectSerialNumber);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal unsafe static extern bool Internal_IsValid(FWeakObjectPtr* Ptr, bool bEvenIfPendingKill, bool bThreadsafeTest);

	public override readonly string ToString()
	{
		nint nativePtr = GetNativePtr();
		if (nativePtr == 0)
		{
			return "(null)";
		}
		return UObjectGlobals.GetName(nativePtr);
	}
}
