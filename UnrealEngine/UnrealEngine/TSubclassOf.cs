using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[StructLayout(LayoutKind.Sequential, Pack = 8)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.Subclass)]
[UnrealStructLayout(8, 8, UnrealReflectionPropertyTypeCode.Subclass, PropertiesSize = 8)]
public readonly struct TSubclassOf<T> : IEquatable<TSubclassOf<T>>, IEqualityOperators<TSubclassOf<T>, TSubclassOf<T>, bool> where T : IUnrealUObject
{
	public readonly nint _NativePtr;

	public TSubclassOf(nint From)
	{
		_NativePtr = From;
	}

	public TSubclassOf(UClassStackOnlyPtr From)
	{
		_NativePtr = From.NativePtr;
	}

	public TSubclassOf(UClass? From)
	{
		_NativePtr = From?._NativePtr ?? IntPtr.Zero;
	}

	public TSubclassOf<TResult> As<TResult>() where TResult : IUnrealUObject
	{
		return new TSubclassOf<TResult>(_NativePtr);
	}

	public UClassStackOnlyPtr Get()
	{
		return UClass.IsChildOf(_NativePtr, T.StaticClass()) ? _NativePtr : IntPtr.Zero;
	}

	public bool IsValid()
	{
		return Get().IsValid();
	}

	public bool Equals(TSubclassOf<T> Other)
	{
		return this == Other;
	}

	public override bool Equals(object? Obj)
	{
		if (Obj is TSubclassOf<T> tSubclassOf)
		{
			return this == tSubclassOf;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((IntPtr)_NativePtr).GetHashCode();
	}

	public static bool operator ==(TSubclassOf<T> A, TSubclassOf<T> B)
	{
		return A._NativePtr == B._NativePtr;
	}

	public static bool operator !=(TSubclassOf<T> A, TSubclassOf<T> B)
	{
		return !(A == B);
	}

	public static implicit operator TSubclassOf<T>(nint ClassPtr)
	{
		return new TSubclassOf<T>(ClassPtr);
	}

	public static implicit operator TSubclassOf<T>(UClassStackOnlyPtr ClassPtr)
	{
		return new TSubclassOf<T>(ClassPtr);
	}

	public static implicit operator TSubclassOf<T>(UClass? ClassPtr)
	{
		return new TSubclassOf<T>(ClassPtr);
	}

	public static implicit operator UClassStackOnlyPtr(TSubclassOf<T> Class)
	{
		return Class.Get();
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

	public UClass? ToUClass()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UClass>(_NativePtr);
	}
}
