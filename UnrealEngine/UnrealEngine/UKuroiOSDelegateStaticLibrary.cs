using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroiOSDelegate.KuroiOSDelegateStaticLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroiOSDelegateStaticLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroiOSDelegate.KuroiOSDelegateStaticLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __DispatchCacheMessage_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroiOSDelegateStaticLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroiOSDelegateStaticLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void DispatchCacheMessage()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DispatchCacheMessage_NativeFunctionPtr, null);
	}

	static UKuroiOSDelegateStaticLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroiOSDelegate.KuroiOSDelegateStaticLibrary");
	}

	protected UKuroiOSDelegateStaticLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
