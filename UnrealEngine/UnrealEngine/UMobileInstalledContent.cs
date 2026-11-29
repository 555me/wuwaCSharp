using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MobilePatchingUtils.MobileInstalledContent")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UMobileInstalledContent : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MobilePatchingUtils.MobileInstalledContent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMobileInstalledContent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMobileInstalledContent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe bool Mount(int PakOrder, string MountPoint)
	{
		FString MountPoint2 = FString.AllocTemp(MountPoint);
		bool result = __Mount_Internal(NativePtr, PakOrder, in MountPoint2);
		FString.NativeDestruct(&MountPoint2);
		return result;
	}

	public float GetInstalledContentSize()
	{
		return __GetInstalledContentSize_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Mount_Internal(nint @this, int PakOrder, in FString MountPoint);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstalledContentSize_Internal(nint @this);

	static UMobileInstalledContent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MobilePatchingUtils.MobileInstalledContent");
	}

	protected UMobileInstalledContent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
