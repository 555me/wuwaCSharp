using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroScreenLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroScreenLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroScreenLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroScreenLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroScreenLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double GetScreenScaledDensity();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double GetScreenLogicalDensity();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double GetScreenDensityDPI();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D GetPhysicalScreenResolutionV2();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D GetPhysicalScreenResolution();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double GetPhysicalScreenDensityDPI();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D GetDisplayScreenResolution();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double ComputePhysicalScreenDensity();

	static UKuroScreenLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroScreenLibrary");
	}

	protected UKuroScreenLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
