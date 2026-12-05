#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public abstract class UnrealUObject : UnrealObject
{
	public int ObjectIndex => Internal_ObjectIndex(_NativePtr);

	public int ObjectSerialNumber => Internal_ObjectSerialNumber(_NativePtr);

	protected UnrealUObject()
	{
		throw new Exception("UnrealUObject cannot be instantiated by script.");
	}

	protected UnrealUObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
		BuiltinUtils.BindNativeUObject(this);
	}

	~UnrealUObject()
	{
		if (_NativePtr != IntPtr.Zero)
		{
			BuiltinUtils.UnbindNativeUObject_GCThread(_NativePtr);
		}
	}

	public override bool IsValid()
	{
		if (_NativePtr != IntPtr.Zero)
		{
			return UObjectGlobals.IsValid(_NativePtr);
		}
		return false;
	}

	public UClassStackOnlyPtr GetClass()
	{
		FastCheckIsValid();
		return Internal_GetClass(_NativePtr);
	}

	public string GetName()
	{
		FastCheckIsValid();
		return Internal_GetName(_NativePtr);
	}

	public FName GetFName()
	{
		FastCheckIsValid();
		return Internal_GetFName(_NativePtr);
	}

	public string GetPathName()
	{
		FastCheckIsValid();
		return Internal_GetPathName(_NativePtr);
	}

	public bool IsA(UClassStackOnlyPtr ClassPtr)
	{
		FastCheckIsValid();
		return Internal_IsA(_NativePtr, ClassPtr);
	}

	public bool IsA<T>() where T : UnrealUObject, IUnrealUObject
	{
		return IsA(T.StaticClass());
	}

	public sealed override string ToString()
	{
		if (!IsValid())
		{
			return "InvalidObject";
		}
		return GetName();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int Internal_ObjectIndex(nint ObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int Internal_ObjectSerialNumber(nint ObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern UClassStackOnlyPtr Internal_GetClass(nint ObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern string Internal_GetName(nint ObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern FName Internal_GetFName(nint ObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern string Internal_GetPathName(nint ObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern bool Internal_IsA(nint ObjectPtr, UClassStackOnlyPtr ClassPtr);
}
