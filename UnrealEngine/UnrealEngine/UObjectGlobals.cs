#define SHARPHEREAL_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Utils;

namespace UnrealEngine;

public static class UObjectGlobals
{
	internal struct Offset
	{
		public nint UObject_ObjectFlags;

		public nint UObject_InternalIndex;

		public nint UObject_ClassPrivate;

		public nint UObject_NamePrivate;

		public nint UObject_OuterPrivate;

		public nint UFunction_FunctionFlags;

		public nint UFunction_ReturnValueOffset;
	}

	internal static Offset _o;

	unsafe static UObjectGlobals()
	{
		fixed (Offset* o = &_o)
		{
			Internal_InitRequireOffset(o);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void Internal_InitRequireOffset(Offset* o);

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

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal unsafe static EObjectFlags GetObjectFlags(nint ObjectPtr)
	{
		if (ObjectPtr == 0)
		{
			return EObjectFlags.RF_NoFlags;
		}
		return *(EObjectFlags*)(ObjectPtr + _o.UObject_ObjectFlags);
	}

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

	public static nint StaticLoadScriptStruct(string InObjectPath, ref nint ScriptStructPtr)
	{
		ScriptStructPtr = StaticLoadScriptStruct(null, InObjectPath);
		if (ScriptStructPtr == 0)
		{
			throw new Exception("Failed to load script struct: " + InObjectPath);
		}
		return ScriptStructPtr;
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

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static string GetName(nint ObjectPtr)
	{
		return GetFName(ObjectPtr).ToCppFormatString();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal unsafe static FName GetFName(nint ObjectPtr)
	{
		if (ObjectPtr == 0)
		{
			return FName.NAME_None;
		}
		return *(FName*)(ObjectPtr + _o.UObject_NamePrivate);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern bool Internal_IsValid(nint ObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern bool Internal_IsValidFast(nint ObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint Internal_GetWorld(nint UObject);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private unsafe static nint Internal_GetOuter(nint UObject)
	{
		if (UObject == 0)
		{
			return 0;
		}
		return *(nint*)(UObject + _o.UObject_OuterPrivate);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal unsafe static int Internal_ObjectIndex(nint ObjectPtr)
	{
		if (ObjectPtr == 0)
		{
			return -1;
		}
		return *(int*)(ObjectPtr + _o.UObject_InternalIndex);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern int Internal_ObjectSerialNumber(nint ObjectPtr);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal unsafe static UClassStackOnlyPtr Internal_GetClass(nint ObjectPtr)
	{
		if (ObjectPtr == 0)
		{
			return default;
		}
		return *(UClassStackOnlyPtr*)(ObjectPtr + _o.UObject_ClassPrivate);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern string Internal_GetPathName(nint ObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern bool Internal_IsA(nint ObjectPtr, UClassStackOnlyPtr ClassPtr);

	public static UWorld? GetWorld(this UObject? Object)
	{
		if (Object != null)
		{
			return BuiltinUtils.GetOrCreateUObjectByNativePointer<UWorld>(Internal_GetWorld(Object.NativePtr));
		}
		return null;
	}

	public static UObject? GetOuter(this UObject? Object)
	{
		if (Object != null)
		{
			return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(Internal_GetOuter(Object.NativePtr));
		}
		return null;
	}
}
