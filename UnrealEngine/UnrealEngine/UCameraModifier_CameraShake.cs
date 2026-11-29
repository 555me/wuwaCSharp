#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CameraModifier_CameraShake")]
[UnrealStructLayout(184, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 184)]
public class UCameraModifier_CameraShake : UCameraModifier, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CameraModifier_CameraShake";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ActiveShakes;

	private TArray<FActiveCameraShakeInfo>? _ActiveShakes;

	internal static int __PropertyOffset_SplitScreenShakeScale;

	public TArray<FActiveCameraShakeInfo> ActiveShakes
	{
		get
		{
			FastCheckIsValid();
			return _ActiveShakes ?? (_ActiveShakes = new TArray<FActiveCameraShakeInfo>(NativePtr + __PropertyOffset_ActiveShakes, this));
		}
		set
		{
			ActiveShakes.CopyAssign(value);
		}
	}

	public unsafe float SplitScreenShakeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SplitScreenShakeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SplitScreenShakeScale) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCameraModifier_CameraShake()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCameraModifier_CameraShake(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UCameraModifier_CameraShake()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CameraModifier_CameraShake");
	}

	protected UCameraModifier_CameraShake(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
