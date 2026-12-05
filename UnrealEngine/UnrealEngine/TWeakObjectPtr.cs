using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
[HasGetTypeHash]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.WeakObject, PropertiesSize = 8)]
public struct TWeakObjectPtr<T> : IEqualityOperators<TWeakObjectPtr<T>, TWeakObjectPtr<T>, bool>, IEquatable<TWeakObjectPtr<T>> where T : UnrealUObject
{
	internal FWeakObjectPtr _WeakObjectPtr;

	public TWeakObjectPtr(in FWeakObjectPtr WeakObjectPtr)
	{
		_WeakObjectPtr = WeakObjectPtr;
	}

	public TWeakObjectPtr(T? TargetObject)
	{
		_WeakObjectPtr = new FWeakObjectPtr(TargetObject);
	}

	public TWeakObjectPtr(UClassStackOnlyPtr ClassPtr)
	{
		_WeakObjectPtr = new FWeakObjectPtr(ClassPtr);
	}

	public TWeakObjectPtr(int ObjectIndex, int ObjectSerialNumber)
	{
		_WeakObjectPtr = new FWeakObjectPtr(ObjectIndex, ObjectSerialNumber);
	}

	public void Reset()
	{
		_WeakObjectPtr.Reset();
	}

	public readonly bool IsValid(bool bEvenIfPendingKill = false, bool bThreadsafeTest = false)
	{
		return _WeakObjectPtr.IsValid(bEvenIfPendingKill, bThreadsafeTest);
	}

	public readonly T? Get()
	{
		return BuiltinUtils.GetOrCreateUObjectByIndexAndSerialNumber<T>(_WeakObjectPtr.ObjectIndex, _WeakObjectPtr.ObjectSerialNumber);
	}

	public readonly string GetName()
	{
		return _WeakObjectPtr.GetName();
	}

	public readonly FName GetFName()
	{
		return _WeakObjectPtr.GetFName();
	}

	public static implicit operator T?(TWeakObjectPtr<T> weak)
	{
		return weak.Get();
	}

	public readonly bool Equals(TWeakObjectPtr<T> other)
	{
		return _WeakObjectPtr.Equals(other._WeakObjectPtr);
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is TWeakObjectPtr<T> other)
		{
			return Equals(other);
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return _WeakObjectPtr.GetHashCode();
	}

	public static bool operator ==(TWeakObjectPtr<T> left, TWeakObjectPtr<T> right)
	{
		return left._WeakObjectPtr == right._WeakObjectPtr;
	}

	public static bool operator !=(TWeakObjectPtr<T> left, TWeakObjectPtr<T> right)
	{
		return left._WeakObjectPtr != right._WeakObjectPtr;
	}

	public static implicit operator TWeakObjectPtr<T>(in FWeakObjectPtr weakObjectPtr)
	{
		return new TWeakObjectPtr<T>(in weakObjectPtr);
	}

	public static implicit operator FWeakObjectPtr(in TWeakObjectPtr<T> weakObjectPtr)
	{
		return weakObjectPtr._WeakObjectPtr;
	}

	public override readonly string ToString()
	{
		return _WeakObjectPtr.ToString();
	}
}
