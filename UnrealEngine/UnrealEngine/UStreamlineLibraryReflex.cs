using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/StreamlineReflexBlueprint.StreamlineLibraryReflex")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UStreamlineLibraryReflex : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/StreamlineReflexBlueprint.StreamlineLibraryReflex";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UStreamlineLibraryReflex()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UStreamlineLibraryReflex(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetReflexMode(EStreamlineReflexMode Mode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern EStreamlineFeatureSupport QueryReflexSupport();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsReflexSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsReflexModeSupported(EStreamlineReflexMode ReflexMode);

	public static TArray<EStreamlineReflexMode> GetSupportedReflexModes()
	{
		return new TArray<EStreamlineReflexMode>(__GetSupportedReflexModes_Internal(), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetRenderLatencyInMs();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern EStreamlineReflexMode GetReflexMode();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetGameToRenderLatencyInMs();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetGameLatencyInMs();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern EStreamlineReflexMode GetDefaultReflexMode();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSupportedReflexModes_Internal();

	static UStreamlineLibraryReflex()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/StreamlineReflexBlueprint.StreamlineLibraryReflex");
	}

	protected UStreamlineLibraryReflex(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
