using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Helper;
using UnrealEngine.Utils;

namespace UnrealEngine;

public class UnrealObjectSetProcessor<T> : NativeSetProcessor<T> where T : UnrealUObject
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override T? Get(nint data, int index)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<T>(data + index);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public unsafe override void Set(nint data, int index, T? value)
	{
		*(nint*)(data + index * IntPtrHelper.Size) = value?._NativePtr ?? IntPtr.Zero;
	}
}
