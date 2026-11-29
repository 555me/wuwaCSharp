#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AndroidPermission.AndroidPermissionCallbackProxy")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UAndroidPermissionCallbackProxy : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AndroidPermission.AndroidPermissionCallbackProxy";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnPermissionsGrantedDynamicDelegate;

	private FAndroidPermissionDynamicDelegate? _OnPermissionsGrantedDynamicDelegate;

	public FAndroidPermissionDynamicDelegate OnPermissionsGrantedDynamicDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnPermissionsGrantedDynamicDelegate ?? (_OnPermissionsGrantedDynamicDelegate = new FAndroidPermissionDynamicDelegate(NativePtr + __PropertyOffset_OnPermissionsGrantedDynamicDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPermissionsGrantedDynamicDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAndroidPermissionCallbackProxy()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAndroidPermissionCallbackProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAndroidPermissionCallbackProxy()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AndroidPermission.AndroidPermissionCallbackProxy");
	}

	protected UAndroidPermissionCallbackProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
