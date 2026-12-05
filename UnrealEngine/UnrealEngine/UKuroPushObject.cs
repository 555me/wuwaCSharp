#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroPushSdk.KuroPushObject")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UKuroPushObject : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroPushSdk.KuroPushObject";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PushSdkMessageBluePrintDelegate;

	private FPushSdkMessageBluePrintDelegate? _PushSdkMessageBluePrintDelegate;

	internal static int __PropertyOffset_AllowedNotificationsDelegate;

	private FAllowedNotificationsDelegate? _AllowedNotificationsDelegate;

	public FPushSdkMessageBluePrintDelegate PushSdkMessageBluePrintDelegate
	{
		get
		{
			FastCheckIsValid();
			return _PushSdkMessageBluePrintDelegate ?? (_PushSdkMessageBluePrintDelegate = new FPushSdkMessageBluePrintDelegate(NativePtr + __PropertyOffset_PushSdkMessageBluePrintDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_PushSdkMessageBluePrintDelegate, value?.NativePtr ?? 0);
		}
	}

	public FAllowedNotificationsDelegate AllowedNotificationsDelegate
	{
		get
		{
			FastCheckIsValid();
			return _AllowedNotificationsDelegate ?? (_AllowedNotificationsDelegate = new FAllowedNotificationsDelegate(NativePtr + __PropertyOffset_AllowedNotificationsDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_AllowedNotificationsDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPushObject()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPushObject(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroPushObject()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroPushSdk.KuroPushObject");
	}

	protected UKuroPushObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
