using System.Runtime.CompilerServices;
using System.Security;
using UnrealEngine.Utils;

namespace UnrealEngine.Extension;

public static class ScriptStructExtension
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TWeakObjectPtr<UScriptStruct> ToWeakScriptStruct(UScriptStructStackOnlyPtr Ptr)
	{
		return new TWeakObjectPtr<UScriptStruct>(BuiltinUtils.GetOrCreateUObjectByNativePointer<UScriptStruct>(Ptr.ScriptStructPtr));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[SecurityCritical]
	public static UScriptStruct ToScriptStruct(UScriptStructStackOnlyPtr Ptr)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UScriptStruct>(Ptr.ScriptStructPtr);
	}
}
