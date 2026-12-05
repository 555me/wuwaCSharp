using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/StreamlineDLSSGBlueprint.StreamlineLibraryDLSSG")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UStreamlineLibraryDLSSG : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/StreamlineDLSSGBlueprint.StreamlineLibraryDLSSG";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UStreamlineLibraryDLSSG()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UStreamlineLibraryDLSSG(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetDLSSGMode(EStreamlineDLSSGMode DLSSGMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern EStreamlineFeatureSupport QueryDLSSGSupport();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDLSSGSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsDLSSGModeSupported(EStreamlineDLSSGMode DLSSGMode);

	public static TArray<EStreamlineDLSSGMode> GetSupportedDLSSGModes()
	{
		return new TArray<EStreamlineDLSSGMode>(__GetSupportedDLSSGModes_Internal(), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern EStreamlineDLSSGMode GetDLSSGMode();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetDLSSGFrameTiming(ref float FrameRateInHertz, ref int FramesPresented);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern EStreamlineDLSSGMode GetDefaultDLSSGMode();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSupportedDLSSGModes_Internal();

	static UStreamlineLibraryDLSSG()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/StreamlineDLSSGBlueprint.StreamlineLibraryDLSSG");
	}

	protected UStreamlineLibraryDLSSG(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
