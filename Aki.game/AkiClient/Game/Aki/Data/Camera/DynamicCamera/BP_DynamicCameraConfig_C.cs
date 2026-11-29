using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Camera.DynamicCamera;

[UnrealObjectPath("/Game/Aki/Data/Camera/DynamicCamera/BP_DynamicCameraConfig.BP_DynamicCameraConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_DynamicCameraConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/DynamicCamera/BP_DynamicCameraConfig.BP_DynamicCameraConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Fov;

	internal static int __PropertyOffset_WorldYawDeg;

	internal static int __PropertyOffset_PitchDeg;

	internal static int __PropertyOffset_RollDeg;

	internal static int __PropertyOffset_ArmLength;

	internal static int __PropertyOffset_CameraOffsetX;

	internal static int __PropertyOffset_CameraOffsetY;

	internal static int __PropertyOffset_CameraOffsetZ;

	internal static int __PropertyOffset_FadeInTime;

	internal static int __PropertyOffset_FadeCurve;

	private SBaseCurve? _FadeCurve;

	internal static int __PropertyOffset_FovTransition;

	private SCameraParameterTransition? _FovTransition;

	internal static int __PropertyOffset_ArmLengthTransition;

	private SCameraParameterTransition? _ArmLengthTransition;

	internal static int __PropertyOffset_YawTransition;

	private SCameraParameterTransition? _YawTransition;

	internal static int __PropertyOffset_PitchTransition;

	private SCameraParameterTransition? _PitchTransition;

	internal static int __PropertyOffset_RollTransition;

	private SCameraParameterTransition? _RollTransition;

	internal static int __PropertyOffset_OffsetXTransition;

	private SCameraParameterTransition? _OffsetXTransition;

	internal static int __PropertyOffset_OffsetYTransition;

	private SCameraParameterTransition? _OffsetYTransition;

	internal static int __PropertyOffset_OffsetZTransition;

	private SCameraParameterTransition? _OffsetZTransition;

	internal static int __PropertyOffset_FollowIdleDelaySec;

	internal static int __PropertyOffset_FollowAngleReturnSec;

	public unsafe float Fov
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fov);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fov) = value;
		}
	}

	public unsafe float WorldYawDeg
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WorldYawDeg);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WorldYawDeg) = value;
		}
	}

	public unsafe float PitchDeg
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchDeg);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchDeg) = value;
		}
	}

	public unsafe float RollDeg
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollDeg);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RollDeg) = value;
		}
	}

	public unsafe float ArmLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLength) = value;
		}
	}

	public unsafe float CameraOffsetX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetX) = value;
		}
	}

	public unsafe float CameraOffsetY
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetY);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetY) = value;
		}
	}

	public unsafe float CameraOffsetZ
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetZ);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraOffsetZ) = value;
		}
	}

	public unsafe float FadeInTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeInTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeInTime) = value;
		}
	}

	public SBaseCurve FadeCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FadeCurve ?? (_FadeCurve = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_FadeCurve, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FadeCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCameraParameterTransition FovTransition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FovTransition ?? (_FovTransition = new SCameraParameterTransition(((UnrealObject)this).NativePtr + __PropertyOffset_FovTransition, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraParameterTransition.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FovTransition, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCameraParameterTransition ArmLengthTransition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ArmLengthTransition ?? (_ArmLengthTransition = new SCameraParameterTransition(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthTransition, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraParameterTransition.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthTransition, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCameraParameterTransition YawTransition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _YawTransition ?? (_YawTransition = new SCameraParameterTransition(((UnrealObject)this).NativePtr + __PropertyOffset_YawTransition, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraParameterTransition.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_YawTransition, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCameraParameterTransition PitchTransition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PitchTransition ?? (_PitchTransition = new SCameraParameterTransition(((UnrealObject)this).NativePtr + __PropertyOffset_PitchTransition, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraParameterTransition.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_PitchTransition, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCameraParameterTransition RollTransition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RollTransition ?? (_RollTransition = new SCameraParameterTransition(((UnrealObject)this).NativePtr + __PropertyOffset_RollTransition, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraParameterTransition.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RollTransition, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCameraParameterTransition OffsetXTransition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OffsetXTransition ?? (_OffsetXTransition = new SCameraParameterTransition(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetXTransition, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraParameterTransition.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_OffsetXTransition, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCameraParameterTransition OffsetYTransition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OffsetYTransition ?? (_OffsetYTransition = new SCameraParameterTransition(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetYTransition, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraParameterTransition.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_OffsetYTransition, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SCameraParameterTransition OffsetZTransition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OffsetZTransition ?? (_OffsetZTransition = new SCameraParameterTransition(((UnrealObject)this).NativePtr + __PropertyOffset_OffsetZTransition, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraParameterTransition.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_OffsetZTransition, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float FollowIdleDelaySec
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowIdleDelaySec);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowIdleDelaySec) = value;
		}
	}

	public unsafe float FollowAngleReturnSec
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowAngleReturnSec);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowAngleReturnSec) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Camera/DynamicCamera/BP_DynamicCameraConfig.BP_DynamicCameraConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_DynamicCameraConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_DynamicCameraConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_DynamicCameraConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
