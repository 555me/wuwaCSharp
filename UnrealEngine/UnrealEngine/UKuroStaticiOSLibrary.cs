using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroStaticiOSLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroStaticiOSLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroStaticiOSLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroStaticiOSLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroStaticiOSLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void OpenAppWithUrl(string url, string failUrl)
	{
		FString url2 = FString.AllocTemp(url);
		FString failUrl2 = FString.AllocTemp(failUrl);
		__OpenAppWithUrl_Internal(in url2, in failUrl2);
		FString.NativeDestruct(&url2);
		FString.NativeDestruct(&failUrl2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetDeviceJailbroken();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenAppWithUrl_Internal(in FString url, in FString failUrl);

	static UKuroStaticiOSLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroStaticiOSLibrary");
	}

	protected UKuroStaticiOSLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
