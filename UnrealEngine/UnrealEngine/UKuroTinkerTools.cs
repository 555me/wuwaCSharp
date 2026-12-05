using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSoHotPatch.KuroTinkerTools")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroTinkerTools : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSoHotPatch.KuroTinkerTools";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroTinkerTools()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroTinkerTools(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void SetCurLoadingVersion(string Version)
	{
		FString Version2 = FString.AllocTemp(Version);
		__SetCurLoadingVersion_Internal(in Version2);
		FString.NativeDestruct(&Version2);
	}

	public unsafe static void LoadPatch(string PatchPath)
	{
		FString PatchPath2 = FString.AllocTemp(PatchPath);
		__LoadPatch_Internal(in PatchPath2);
		FString.NativeDestruct(&PatchPath2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsTinkerPackaged();

	public unsafe static string GetCurUsingVersion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurUsingVersion_Internal());
	}

	public unsafe static string GetCurLoadingVersion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurLoadingVersion_Internal());
	}

	public unsafe static string GetCurApplyingVersion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurApplyingVersion_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CleanPatch();

	public unsafe static void CheckLib(int ObjId, string Hash)
	{
		FString Hash2 = FString.AllocTemp(Hash);
		__CheckLib_Internal(ObjId, in Hash2);
		FString.NativeDestruct(&Hash2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCurLoadingVersion_Internal(in FString Version);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LoadPatch_Internal(in FString PatchPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurUsingVersion_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurLoadingVersion_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurApplyingVersion_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CheckLib_Internal(int ObjId, in FString Hash);

	static UKuroTinkerTools()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSoHotPatch.KuroTinkerTools");
	}

	protected UKuroTinkerTools(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
