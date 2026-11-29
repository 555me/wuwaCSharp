#define SHARPHEREAL_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Utils;

namespace UnrealEngine;

public static class UObjectGlobals
{
	public static T? DuplicateObject<T>(T source, UnrealUObject outer) where T : UnrealUObject
	{
		try
		{
			if (source == null || outer == null || source._NativePtr == IntPtr.Zero || outer._NativePtr == IntPtr.Zero)
			{
				return null;
			}
			return BuiltinUtils.GetOrCreateUObjectByNativePointer(Internal_DuplicateObject(source._NativePtr, outer._NativePtr)) as T;
		}
		finally
		{
			GC.KeepAlive(source);
			GC.KeepAlive(outer);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern nint Internal_DuplicateObject(nint source, nint outer);

	public unsafe static UnrealUObject? StaticLoadObject(UClassStackOnlyPtr ObjectClass, UnrealUObject? InOuter, string InName)
	{
		if (string.IsNullOrEmpty(InName))
		{
			return null;
		}
		fixed (char* inName = InName)
		{
			return BuiltinUtils.GetOrCreateUObjectByNativePointer(Internal_StaticLoadObject(ObjectClass, InOuter?._NativePtr ?? 0, inName));
		}
	}

	public unsafe static nint StaticLoadClass(UnrealUObject? InOuter, string InName)
	{
		if (string.IsNullOrEmpty(InName))
		{
			return 0;
		}
		fixed (char* inName = InName)
		{
			return Internal_StaticLoadClass(InOuter?._NativePtr ?? 0, inName);
		}
	}

	public unsafe static nint StaticLoadScriptStruct(UnrealUObject? InOuter, string InName)
	{
		if (string.IsNullOrEmpty(InName))
		{
			return 0;
		}
		fixed (char* inName = InName)
		{
			return Internal_StaticLoadScriptStruct(InOuter?._NativePtr ?? 0, inName);
		}
	}

	public unsafe static nint StaticLoadDelegateFunction(UnrealUObject? InOuter, string InName)
	{
		if (string.IsNullOrEmpty(InName))
		{
			return 0;
		}
		fixed (char* inName = InName)
		{
			return Internal_StaticLoadDelegateFunction(InOuter?._NativePtr ?? 0, inName);
		}
	}

	public unsafe static nint StaticLoadDelegateFunctionChecked(UnrealUObject? InOuter, string InName)
	{
		if (string.IsNullOrEmpty(InName))
		{
			SharpherealAssert.Assert(false, "Failed to load delegate function with ", (object)InName);
			return 0;
		}
		fixed (char* inName = InName)
		{
			nint num = Internal_StaticLoadDelegateFunction(InOuter?._NativePtr ?? 0, inName);
			SharpherealAssert.Assert(num != 0, "Failed to load delegate function with ", (object)InName);
			return num;
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal unsafe static extern nint Internal_StaticLoadObject(UClassStackOnlyPtr ObjectClass, nint InOuter, char* InName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal unsafe static extern nint Internal_StaticLoadClass(nint InOuter, char* InName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal unsafe static extern nint Internal_StaticLoadScriptStruct(nint InOuter, char* InName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal unsafe static extern nint Internal_StaticLoadDelegateFunction(nint InOuter, char* InName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern string GetName(nint ObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern FName GetFName(nint ObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern bool IsValid(nint ObjectPtr);

	public static nint StaticLoadScriptStruct(string InObjectPath, ref nint ScriptStructPtr)
	{
		ScriptStructPtr = StaticLoadScriptStruct(null, InObjectPath);
		if (ScriptStructPtr == 0)
		{
			throw new Exception("Failed to load script struct: " + InObjectPath);
		}
		return ScriptStructPtr;
	}
}
