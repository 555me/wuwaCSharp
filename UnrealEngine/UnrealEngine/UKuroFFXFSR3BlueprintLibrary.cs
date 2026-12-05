using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroFFXFSR3BlueprintLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroFFXFSR3BlueprintLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroFFXFSR3BlueprintLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroFFXFSR3BlueprintLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroFFXFSR3BlueprintLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool SupportFSR3();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool SupportFI();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsGlobalSwitchOn();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDeviceAMD();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DumpAMDGPUInfos();

	static UKuroFFXFSR3BlueprintLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroFFXFSR3BlueprintLibrary");
	}

	protected UKuroFFXFSR3BlueprintLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
