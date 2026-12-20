#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CameraActor")]
[UnrealStructLayout(3744, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3744)]
public class ACameraActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CameraActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CameraComponent;

	internal static int __PropertyOffset_SceneComponent;

	internal static int __PropertyOffset_bConstrainAspectRatio_DEPRECATED;

	internal static byte __PropertyMask_bConstrainAspectRatio_DEPRECATED;

	internal static int __PropertyOffset_AspectRatio_DEPRECATED;

	internal static int __PropertyOffset_FOVAngle_DEPRECATED;

	internal static int __PropertyOffset_PostProcessBlendWeight_DEPRECATED;

	internal static int __PropertyOffset_PostProcessSettings_DEPRECATED;

	private FPostProcessSettings? _PostProcessSettings_DEPRECATED;

	public unsafe UCameraComponent? CameraComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCameraComponent>((void**)(NativePtr + __PropertyOffset_CameraComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CameraComponent), value);
		}
	}

	public unsafe USceneComponent? SceneComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_SceneComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SceneComponent), value);
		}
	}

	public unsafe bool bConstrainAspectRatio_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bConstrainAspectRatio_DEPRECATED) & __PropertyMask_bConstrainAspectRatio_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bConstrainAspectRatio_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bConstrainAspectRatio_DEPRECATED) & ~__PropertyMask_bConstrainAspectRatio_DEPRECATED) | (value ? __PropertyMask_bConstrainAspectRatio_DEPRECATED : 0));
		}
	}

	public unsafe float AspectRatio_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AspectRatio_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AspectRatio_DEPRECATED) = value;
		}
	}

	public unsafe float FOVAngle_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FOVAngle_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FOVAngle_DEPRECATED) = value;
		}
	}

	public unsafe float PostProcessBlendWeight_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PostProcessBlendWeight_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PostProcessBlendWeight_DEPRECATED) = value;
		}
	}

	public FPostProcessSettings PostProcessSettings_DEPRECATED
	{
		get
		{
			FastCheckIsValid();
			return _PostProcessSettings_DEPRECATED ?? (_PostProcessSettings_DEPRECATED = new FPostProcessSettings(NativePtr + __PropertyOffset_PostProcessSettings_DEPRECATED, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FPostProcessSettings.StaticStruct(), NativePtr + __PropertyOffset_PostProcessSettings_DEPRECATED, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ACameraActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ACameraActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public int GetAutoActivatePlayerIndex()
	{
		return __GetAutoActivatePlayerIndex_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetAutoActivatePlayerIndex_Internal(nint @this);

	static ACameraActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CameraActor");
	}

	protected ACameraActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
