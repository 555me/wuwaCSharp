using System.Runtime.CompilerServices;
using UnrealEngine.Utils;

namespace UnrealEngine.Extension;

public static class UObjectExtensions
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint Internal_GetWorld(nint UObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint Internal_GetOuter(nint UObject);

	public static UWorld? GetWorld(this UObject? Object)
	{
		if (Object != null && Object._NativePtr != 0)
		{
			return BuiltinUtils.GetOrCreateUObjectByNativePointer<UWorld>(Internal_GetWorld(Object._NativePtr));
		}
		return null;
	}

	public static UObject? GetOuter(this UObject? Object)
	{
		if (Object != null && Object._NativePtr != 0)
		{
			return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(Internal_GetOuter(Object._NativePtr));
		}
		return null;
	}
}
