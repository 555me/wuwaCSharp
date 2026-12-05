using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroResourceSystemFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroResourceSystemFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroResourceSystemFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroResourceSystemFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroResourceSystemFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static bool TryGetAssetBlockInfo(string AssetPath, ref string OutReason)
	{
		FString AssetPath2 = FString.AllocTemp(AssetPath);
		FString OutReason2 = FString.AllocTemp(OutReason);
		bool result = __TryGetAssetBlockInfo_Internal(in AssetPath2, ref OutReason2);
		FString.NativeDestruct(&AssetPath2);
		OutReason = FString.ToString(in OutReason2);
		FString.NativeDestruct(&OutReason2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetCallbackTimeLimit(float TimeLimit);

	public static void RefreshBlockedAssetPath(ref TSet<string>? OpenActivityTypes)
	{
		__RefreshBlockedAssetPath_Internal((OpenActivityTypes ?? new TSet<string>()).NativeSetPtr);
	}

	public unsafe static bool IsAssetBlocked(string AssetPath)
	{
		FString AssetPath2 = FString.AllocTemp(AssetPath);
		bool result = __IsAssetBlocked_Internal(in AssetPath2);
		FString.NativeDestruct(&AssetPath2);
		return result;
	}

	public static void Initialize(UWorld? World, float TimeLimit)
	{
		__Initialize_Internal(World?.NativePtr ?? IntPtr.Zero, TimeLimit);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Clear();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TryGetAssetBlockInfo_Internal(in FString AssetPath, ref FString OutReason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshBlockedAssetPath_Internal(nint OpenActivityTypes);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAssetBlocked_Internal(in FString AssetPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Initialize_Internal(nint World, float TimeLimit);

	static UKuroResourceSystemFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroResourceSystemFunctionLibrary");
	}

	protected UKuroResourceSystemFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
