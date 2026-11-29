using System.Runtime.CompilerServices;
using UnrealEngine.Helper;
using UnrealEngine.Utils;

namespace UnrealEngine.Marshal;

internal class UnrealUObjectMarshallingProcessor<T> : IPropertyMarshallingProcessor<T>
{
	public unsafe static int Size { get; } = sizeof(void*);

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public unsafe static void Write(byte* buffer, ref int offset, in T value)
	{
		*(nint*)(buffer + offset) = (value as UnrealUObject)?._NativePtr ?? 0;
		offset += IntPtrHelper.Size;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public unsafe static T? Read(byte* buffer, ref int offset)
	{
		nint nativeObjectPtr = *(nint*)(buffer + offset);
		offset += IntPtrHelper.Size;
		return (T)(object)BuiltinUtils.GetOrCreateUObjectByNativePointer(nativeObjectPtr);
	}

	unsafe static void IPropertyMarshallingProcessor<T>.Write(byte* buffer, ref int offset, in T value)
	{
		Write(buffer, ref offset, in value);
	}
}
