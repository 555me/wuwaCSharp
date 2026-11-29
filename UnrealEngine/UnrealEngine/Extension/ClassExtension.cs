using System.Runtime.CompilerServices;
using System.Security;
using UnrealEngine.Utils;

namespace UnrealEngine.Extension;

public static class ClassExtension
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TWeakObjectPtr<UClass> ToWeakClass(this UClassStackOnlyPtr Ptr)
	{
		return new TWeakObjectPtr<UClass>(Ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[SecurityCritical]
	public static UClass ToClass(this UClassStackOnlyPtr Ptr)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UClass>(Ptr.NativePtr);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static UClassStackOnlyPtr ToClassStackOnlyPtr(this UClass UClass)
	{
		return new UClassStackOnlyPtr(UClass._NativePtr);
	}
}
