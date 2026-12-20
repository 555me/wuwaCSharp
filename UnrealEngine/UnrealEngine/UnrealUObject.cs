using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[ConsoleVariableBool("cs.IsValidFast", true, "Enable Fast IsValid", EConsoleVariableFlags.ECVF_Default)]
public abstract class UnrealUObject : UnrealObject
{
	private static readonly bool bEnableIsValidFast = Get_cs_IsValidFast();

	public int ObjectIndex
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return UObjectGlobals.Internal_ObjectIndex(NativePtr);
		}
	}

	public int ObjectSerialNumber
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return UObjectGlobals.Internal_ObjectSerialNumber(NativePtr);
		}
	}

	public EObjectFlags ObjectFlags
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return UObjectGlobals.GetObjectFlags(NativePtr);
		}
	}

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

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override bool IsValid()
	{
		if (_NativePtr != IntPtr.Zero)
		{
			if (!bEnableIsValidFast)
			{
				return UObjectGlobals.Internal_IsValid(_NativePtr);
			}
			return UObjectGlobals.Internal_IsValidFast(_NativePtr);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool IsValidFast()
	{
		if (_NativePtr != IntPtr.Zero)
		{
			return UObjectGlobals.Internal_IsValidFast(_NativePtr);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool IsValidNative()
	{
		if (_NativePtr != IntPtr.Zero)
		{
			return UObjectGlobals.Internal_IsValid(_NativePtr);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public UClassStackOnlyPtr GetClass()
	{
		return UObjectGlobals.Internal_GetClass(NativePtr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetName()
	{
		return UObjectGlobals.GetName(NativePtr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public FName GetFName()
	{
		return UObjectGlobals.GetFName(NativePtr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public string GetPathName()
	{
		return UObjectGlobals.Internal_GetPathName(NativePtr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool IsA(UClassStackOnlyPtr ClassPtr)
	{
		return UObjectGlobals.Internal_IsA(NativePtr, ClassPtr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool IsA<T>() where T : UnrealUObject, IUnrealUObject
	{
		return IsA(T.StaticClass());
	}

	public UnrealUObject? GetDefaultObject(bool bCreateIfNeeded = true)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer(UnrealReflectionUtils.GetDefaultObject(GetClass(), bCreateIfNeeded));
	}

	public sealed override string ToString()
	{
		if (!IsValid())
		{
			return "InvalidObject";
		}
		return GetName();
	}

	public static bool Get_cs_IsValidFast()
	{
		return IConsoleManager.GetConsoleBoolVariable("cs.IsValidFast");
	}

	public static bool Set_cs_IsValidFast(bool Value, EConsoleVariableFlags Flags = EConsoleVariableFlags.ECVF_SetByCode)
	{
		return IConsoleManager.SetConsoleVariable("cs.IsValidFast", Value, Flags);
	}
}
