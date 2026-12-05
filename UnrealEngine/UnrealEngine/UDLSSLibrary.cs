using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/DLSSBlueprint.DLSSLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UDLSSLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/DLSSBlueprint.DLSSLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDLSSLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDLSSLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetDLSSSharpness(float Sharpness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetDLSSMode(UDLSSMode DLSSMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern UDLSSSupport QueryDLSSSupport();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern UDLSSSupport QueryDLSSRRSupport();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDLSSSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDLSSRRSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDLSSRREnabled();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDLSSModeSupported(UDLSSMode DLSSMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDLSSEnabled();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDLAAEnabled();

	public static TArray<UDLSSMode> GetSupportedDLSSModes()
	{
		return new TArray<UDLSSMode>(__GetSupportedDLSSModes_Internal(), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetDLSSSharpness();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetDLSSScreenPercentageRange(ref float MinScreenPercentage, ref float MaxScreenPercentage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetDLSSRRMinimumDriverVersion(ref int MinDriverVersionMajor, ref int MinDriverVersionMinor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetDLSSModeInformation(UDLSSMode DLSSMode, FVector2D ScreenResolution, ref bool bIsSupported, ref float OptimalScreenPercentage, ref bool bIsFixedScreenPercentage, ref float MinScreenPercentage, ref float MaxScreenPercentage, ref float OptimalSharpness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern UDLSSMode GetDLSSMode();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetDLSSMinimumDriverVersion(ref int MinDriverVersionMajor, ref int MinDriverVersionMinor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern UDLSSMode GetDefaultDLSSMode();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnableDLSSRR(bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnableDLSS(bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnableDLAA(bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSupportedDLSSModes_Internal();

	static UDLSSLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/DLSSBlueprint.DLSSLibrary");
	}

	protected UDLSSLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
