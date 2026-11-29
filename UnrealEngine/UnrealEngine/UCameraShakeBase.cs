using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CameraShakeBase")]
[UnrealStructLayout(176, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 176)]
public abstract class UCameraShakeBase : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CameraShakeBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bSingleInstance;

	internal static int __PropertyOffset_ShakeScale;

	internal static int __PropertyOffset_TimeDilation;

	internal static int __PropertyOffset_CameraManager;

	public unsafe bool bSingleInstance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSingleInstance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSingleInstance) = value;
		}
	}

	public unsafe float ShakeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShakeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShakeScale) = value;
		}
	}

	public unsafe float TimeDilation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TimeDilation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TimeDilation) = value;
		}
	}

	public unsafe APlayerCameraManager? CameraManager
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<APlayerCameraManager>((void**)(NativePtr + __PropertyOffset_CameraManager));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CameraManager), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UCameraShakeBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CameraShakeBase");
	}

	protected UCameraShakeBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UCameraShakeBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
