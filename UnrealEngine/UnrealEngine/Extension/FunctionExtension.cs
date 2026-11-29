using System.Runtime.CompilerServices;
using System.Security;
using UnrealEngine.Utils;

namespace UnrealEngine.Extension;

public static class FunctionExtension
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TWeakObjectPtr<UFunction> ToWeakFunction(UFunctionStackOnlyPtr Ptr)
	{
		return new TWeakObjectPtr<UFunction>(BuiltinUtils.GetOrCreateUObjectByNativePointer<UFunction>(Ptr.FunctionPtr));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[SecurityCritical]
	public static UFunction ToFunction(UFunctionStackOnlyPtr Ptr)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UFunction>(Ptr.FunctionPtr);
	}
}
