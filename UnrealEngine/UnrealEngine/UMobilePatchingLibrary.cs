using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MobilePatchingUtils.MobilePatchingLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UMobilePatchingLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MobilePatchingUtils.MobilePatchingLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMobilePatchingLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMobilePatchingLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void RequestContent(string RemoteManifestURL, string CloudURL, string InstallDirectory, FOnRequestContentSucceeded? OnSucceeded, FOnRequestContentFailed? OnFailed)
	{
		FString RemoteManifestURL2 = FString.AllocTemp(RemoteManifestURL);
		FString CloudURL2 = FString.AllocTemp(CloudURL);
		FString InstallDirectory2 = FString.AllocTemp(InstallDirectory);
		__RequestContent_Internal(in RemoteManifestURL2, in CloudURL2, in InstallDirectory2, OnSucceeded?.NativePtr ?? 0, OnFailed?.NativePtr ?? 0);
		FString.NativeDestruct(&RemoteManifestURL2);
		FString.NativeDestruct(&CloudURL2);
		FString.NativeDestruct(&InstallDirectory2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasActiveWiFiConnection();

	public static TArray<string> GetSupportedPlatformNames()
	{
		return new TArray<string>(__GetSupportedPlatformNames_Internal(), null);
	}

	public unsafe static UMobileInstalledContent? GetInstalledContent(string InstallDirectory)
	{
		FString InstallDirectory2 = FString.AllocTemp(InstallDirectory);
		UMobileInstalledContent? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMobileInstalledContent>(__GetInstalledContent_Internal(in InstallDirectory2));
		FString.NativeDestruct(&InstallDirectory2);
		return orCreateUObjectByNativePointer;
	}

	public unsafe static string GetActiveDeviceProfileName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetActiveDeviceProfileName_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RequestContent_Internal(in FString RemoteManifestURL, in FString CloudURL, in FString InstallDirectory, nint OnSucceeded, nint OnFailed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSupportedPlatformNames_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstalledContent_Internal(in FString InstallDirectory);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetActiveDeviceProfileName_Internal();

	static UMobilePatchingLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MobilePatchingUtils.MobilePatchingLibrary");
	}

	protected UMobilePatchingLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
