#define SHARPHEREAL_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;

namespace UnrealEngine.Utils;

public static class BuiltinUtils
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint AllocNativeUObject(UClassStackOnlyPtr UClassPtr, UnrealObject? Outer = null, FName Name = default(FName), EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags);

	public static UnrealUObject? GetOrCreateUObjectByNativePointer(nint NativeObjectPtr)
	{
		if (NativeObjectPtr == IntPtr.Zero)
		{
			return null;
		}
		UnrealUObject unrealUObject = GetUObjectByNativePointer_Internal(NativeObjectPtr);
		if (unrealUObject == null)
		{
			unrealUObject = CreateUObjectByNativePointer_Internal(NativeObjectPtr);
		}
		return unrealUObject;
	}

	public static T? GetOrCreateUObjectByNativePointer<T>(nint NativeObjectPtr) where T : UnrealUObject
	{
		if (NativeObjectPtr == IntPtr.Zero)
		{
			return null;
		}
		UnrealUObject unrealUObject = GetUObjectByNativePointer_Internal(NativeObjectPtr);
		if (unrealUObject == null)
		{
			unrealUObject = CreateUObjectByNativePointer_Internal(NativeObjectPtr);
		}
		if (!(unrealUObject is T result))
		{
			SharpherealAssert.Assert(Condition: false, "CastFail: Except " + typeof(T).Name + ", Actual " + (unrealUObject?.GetType().Name ?? "null"));
			return null;
		}
		return result;
	}

	public static T? GetOrCreateUObjectAsInterfaceByNativePointer<T>(nint NativeObjectPtr) where T : class, IUnrealObject
	{
		if (NativeObjectPtr == IntPtr.Zero)
		{
			return null;
		}
		UnrealUObject unrealUObject = GetUObjectByNativePointer_Internal(NativeObjectPtr);
		if (unrealUObject == null)
		{
			unrealUObject = CreateUObjectByNativePointer_Internal(NativeObjectPtr);
		}
		if (!(unrealUObject is T result))
		{
			SharpherealAssert.Assert(Condition: false, "CastFail: Except " + typeof(T).Name + ", Actual " + (unrealUObject?.GetType().Name ?? "null"));
			return null;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern nint GetNativePtrByIndexAndSerialNumberInternal(int ObjectIndex, int ObjectSerialNumber);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern UnrealUObject? GetOrCreateUObjectByIndexAndSerialNumberInternal(int ObjectIndex, int ObjectSerialNumber);

	public static T? GetOrCreateUObjectByIndexAndSerialNumber<T>(int ObjectIndex, int ObjectSerialNumber) where T : UnrealUObject
	{
		return GetOrCreateUObjectByIndexAndSerialNumberInternal(ObjectIndex, ObjectSerialNumber) as T;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long GetUObjectIndexAndSerialNumber(nint NativeObjectPtr);

	public static void GetUObjectIndexAndSerialNumber(nint NativeObjectPtr, out int ObjectIndex, out int ObjectSerialNumber)
	{
		long uObjectIndexAndSerialNumber = GetUObjectIndexAndSerialNumber(NativeObjectPtr);
		ObjectIndex = (int)(uObjectIndexAndSerialNumber >> 32);
		ObjectSerialNumber = (int)(uObjectIndexAndSerialNumber & 0xFFFFFFFFu);
	}

	public static void GetClassIndexAndSerialNumber(UClassStackOnlyPtr StackOnlyClassPtr, out int ObjectIndex, out int ObjectSerialNumber)
	{
		GetUObjectIndexAndSerialNumber(StackOnlyClassPtr.NativePtr, out ObjectIndex, out ObjectSerialNumber);
	}

	public static UClassStackOnlyPtr GetClassPtrByIndexAndSerialNumber(int ObjectIndex, int ObjectSerialNumber)
	{
		return GetNativePtrByIndexAndSerialNumberInternal(ObjectIndex, ObjectSerialNumber);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BindNativeUObject(UnrealUObject Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnbindNativeUObject_GCThread(nint NativeObjectPtr);

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public unsafe static void ObjectPropertySetter(void** PropertyPtr, IUnrealUObject? OtherObject)
	{
		*PropertyPtr = (void*)(OtherObject?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public unsafe static T? ObjectPropertyGetter<T>(void** PropertyPtr) where T : UnrealUObject
	{
		void* ptr = *PropertyPtr;
		if (ptr == null)
		{
			return null;
		}
		return GetOrCreateUObjectByNativePointer<T>((nint)ptr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern UnrealUObject? GetUObjectByNativePointer_Internal(nint NativeObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern UnrealUObject CreateUObjectByNativePointer_Internal(nint NativeObjectPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void AddRefForUUserDefinedStruct(nint UUserDefinedStructPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DecRefForUUserDefinedStruct(nint UUserDefinedStructPtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void* Malloc(nuint Size, uint Alignment = 0u);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void* Calloc(nuint Size, uint Alignment = 0u);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void* Realloc(void* Ptr, nuint Size, uint Alignment = 0u);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void Free(void* Size);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void Memmove(void* Dst, void* Src, nuint Size);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void Memcpy(void* Dst, void* Src, nuint Size);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public unsafe static extern void Memset(void* Dst, int Val, nuint Size);

	public unsafe static T* StackAllocAligned<T>(Span<byte> Stack, int Alignment = 0) where T : unmanaged
	{
		if (Alignment == 0)
		{
			Alignment = ((sizeof(T) >= 16) ? 16 : 8);
		}
		return (T*)((nuint)((byte*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(Stack)) + ((nint)Alignment - (nint)1)) & (nuint)(~(nint)(Alignment - 1)));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsNativePtrValidLowLevelFast(UnrealObject @object)
	{
		return IsNativePtrValidLowLevelFast(@object._NativePtr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsNativePtrValidLowLevelFast(nint @this)
	{
		if (@this == 0 || @this < 256)
		{
			return false;
		}
		if ((@this & 7) != 0)
		{
			return false;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern int GetUFunctionParamsLayout(nint UFunctionPtr, void* UFunctionParamsLayout, int ParamsNum);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe static void GetUFunctionParamsLayoutCheck(nint UFunctionPtr, void* UFunctionParamsLayout, int ParamsNum)
	{
		if (GetUFunctionParamsLayout(UFunctionPtr, UFunctionParamsLayout, ParamsNum) != ParamsNum)
		{
			throw new UFunctionBindingException();
		}
	}
}
