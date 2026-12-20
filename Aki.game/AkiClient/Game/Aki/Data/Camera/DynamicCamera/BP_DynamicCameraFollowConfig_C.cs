using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Camera.DynamicCamera;

[UnrealObjectPath("/Game/Aki/Data/Camera/DynamicCamera/BP_DynamicCameraFollowConfig.BP_DynamicCameraFollowConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_DynamicCameraFollowConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/DynamicCamera/BP_DynamicCameraFollowConfig.BP_DynamicCameraFollowConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SocketName;

	internal static int __PropertyOffset_ForwardEdgeMin;

	internal static int __PropertyOffset_ForwardEdgeMax;

	internal static int __PropertyOffset_ForwardDeadZoneMin;

	internal static int __PropertyOffset_ForwardDeadZoneMax;

	internal static int __PropertyOffset_ForwardSpeed;

	internal static int __PropertyOffset_RightEdgeMin;

	internal static int __PropertyOffset_RightEdgeMax;

	internal static int __PropertyOffset_RightDeadZoneMin;

	internal static int __PropertyOffset_RightDeadZoneMax;

	internal static int __PropertyOffset_RightSpeed;

	internal static int __PropertyOffset_UpEdgeMin;

	internal static int __PropertyOffset_UpEdgeMax;

	internal static int __PropertyOffset_UpDeadZoneMin;

	internal static int __PropertyOffset_UpDeadZoneMax;

	internal static int __PropertyOffset_UpSpeed;

	internal static int __PropertyOffset_FollowYawSpeedMax;

	internal static int __PropertyOffset_FollowPitchSpeedMax;

	internal static int __PropertyOffset_BoundaryTolerance;

	internal static int __PropertyOffset_RotationFirstEnabled;

	internal static int __PropertyOffset_YawCorrectionMin;

	internal static int __PropertyOffset_YawCorrectionMax;

	internal static int __PropertyOffset_PitchCorrectionMin;

	internal static int __PropertyOffset_PitchCorrectionMax;

	internal static int __PropertyOffset_OverheadYawDisablePitchDeg;

	internal static int __PropertyOffset_PreferXRay;

	internal static int __PropertyOffset_CollisionInSpeed;

	internal static int __PropertyOffset_CollisionOutSpeed;

	public unsafe string SocketName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SocketName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SocketName), value);
		}
	}

	public unsafe float ForwardEdgeMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardEdgeMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardEdgeMin) = value;
		}
	}

	public unsafe float ForwardEdgeMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardEdgeMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardEdgeMax) = value;
		}
	}

	public unsafe float ForwardDeadZoneMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardDeadZoneMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardDeadZoneMin) = value;
		}
	}

	public unsafe float ForwardDeadZoneMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardDeadZoneMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardDeadZoneMax) = value;
		}
	}

	public unsafe float ForwardSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardSpeed) = value;
		}
	}

	public unsafe float RightEdgeMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightEdgeMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightEdgeMin) = value;
		}
	}

	public unsafe float RightEdgeMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightEdgeMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightEdgeMax) = value;
		}
	}

	public unsafe float RightDeadZoneMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightDeadZoneMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightDeadZoneMin) = value;
		}
	}

	public unsafe float RightDeadZoneMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightDeadZoneMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightDeadZoneMax) = value;
		}
	}

	public unsafe float RightSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RightSpeed) = value;
		}
	}

	public unsafe float UpEdgeMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpEdgeMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpEdgeMin) = value;
		}
	}

	public unsafe float UpEdgeMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpEdgeMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpEdgeMax) = value;
		}
	}

	public unsafe float UpDeadZoneMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpDeadZoneMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpDeadZoneMin) = value;
		}
	}

	public unsafe float UpDeadZoneMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpDeadZoneMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpDeadZoneMax) = value;
		}
	}

	public unsafe float UpSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_UpSpeed) = value;
		}
	}

	public unsafe float FollowYawSpeedMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowYawSpeedMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowYawSpeedMax) = value;
		}
	}

	public unsafe float FollowPitchSpeedMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowPitchSpeedMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowPitchSpeedMax) = value;
		}
	}

	public unsafe float BoundaryTolerance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoundaryTolerance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoundaryTolerance) = value;
		}
	}

	public unsafe bool RotationFirstEnabled
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationFirstEnabled);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationFirstEnabled) = value;
		}
	}

	public unsafe float YawCorrectionMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_YawCorrectionMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_YawCorrectionMin) = value;
		}
	}

	public unsafe float YawCorrectionMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_YawCorrectionMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_YawCorrectionMax) = value;
		}
	}

	public unsafe float PitchCorrectionMin
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchCorrectionMin);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchCorrectionMin) = value;
		}
	}

	public unsafe float PitchCorrectionMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchCorrectionMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PitchCorrectionMax) = value;
		}
	}

	public unsafe float OverheadYawDisablePitchDeg
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverheadYawDisablePitchDeg);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverheadYawDisablePitchDeg) = value;
		}
	}

	public unsafe bool PreferXRay
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PreferXRay);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PreferXRay) = value;
		}
	}

	public unsafe float CollisionInSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionInSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionInSpeed) = value;
		}
	}

	public unsafe float CollisionOutSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionOutSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionOutSpeed) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Camera/DynamicCamera/BP_DynamicCameraFollowConfig.BP_DynamicCameraFollowConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_DynamicCameraFollowConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_DynamicCameraFollowConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_DynamicCameraFollowConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
