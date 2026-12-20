#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroCustomMovementBudClimbing")]
[UnrealStructLayout(1008, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1008)]
public class UKuroCustomMovementBudClimbing : UKuroCustomMovementExtension, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMovement.KuroCustomMovementBudClimbing";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GravityScale;

	internal static int __PropertyOffset_LaunchParams;

	private FKuroBudClimbingLaunchParams? _LaunchParams;

	internal static int __PropertyOffset_CruiseParams;

	private FKuroBudClimbingCruiseParams? _CruiseParams;

	internal static int __PropertyOffset_ArriveParams;

	private FKuroBudClimbingArriveParams? _ArriveParams;

	internal static int __PropertyOffset_FloatingParams;

	private FKuroBudClimbingFloatingParams? _FloatingParams;

	internal static int __PropertyOffset_HandOffsetParams;

	private FKuroBudClimbingHandOffsetParams? _HandOffsetParams;

	internal static int __PropertyOffset_bDebugDraw;

	internal static int __PropertyOffset_BudClimbingConfigHelper;

	public unsafe float GravityScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GravityScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GravityScale) = value;
		}
	}

	public FKuroBudClimbingLaunchParams LaunchParams
	{
		get
		{
			FastCheckIsValid();
			return _LaunchParams ?? (_LaunchParams = new FKuroBudClimbingLaunchParams(NativePtr + __PropertyOffset_LaunchParams, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroBudClimbingLaunchParams.StaticStruct(), NativePtr + __PropertyOffset_LaunchParams, value.NativePtr);
		}
	}

	public FKuroBudClimbingCruiseParams CruiseParams
	{
		get
		{
			FastCheckIsValid();
			return _CruiseParams ?? (_CruiseParams = new FKuroBudClimbingCruiseParams(NativePtr + __PropertyOffset_CruiseParams, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroBudClimbingCruiseParams.StaticStruct(), NativePtr + __PropertyOffset_CruiseParams, value.NativePtr);
		}
	}

	public FKuroBudClimbingArriveParams ArriveParams
	{
		get
		{
			FastCheckIsValid();
			return _ArriveParams ?? (_ArriveParams = new FKuroBudClimbingArriveParams(NativePtr + __PropertyOffset_ArriveParams, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroBudClimbingArriveParams.StaticStruct(), NativePtr + __PropertyOffset_ArriveParams, value.NativePtr);
		}
	}

	public FKuroBudClimbingFloatingParams FloatingParams
	{
		get
		{
			FastCheckIsValid();
			return _FloatingParams ?? (_FloatingParams = new FKuroBudClimbingFloatingParams(NativePtr + __PropertyOffset_FloatingParams, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroBudClimbingFloatingParams.StaticStruct(), NativePtr + __PropertyOffset_FloatingParams, value.NativePtr);
		}
	}

	public FKuroBudClimbingHandOffsetParams HandOffsetParams
	{
		get
		{
			FastCheckIsValid();
			return _HandOffsetParams ?? (_HandOffsetParams = new FKuroBudClimbingHandOffsetParams(NativePtr + __PropertyOffset_HandOffsetParams, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroBudClimbingHandOffsetParams.StaticStruct(), NativePtr + __PropertyOffset_HandOffsetParams, value.NativePtr);
		}
	}

	public unsafe bool bDebugDraw
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDebugDraw);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDebugDraw) = value;
		}
	}

	public unsafe UKuroConfigHelperNew? BudClimbingConfigHelper
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroConfigHelperNew>((void**)(NativePtr + __PropertyOffset_BudClimbingConfigHelper));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BudClimbingConfigHelper), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCustomMovementBudClimbing()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCustomMovementBudClimbing(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SnapToGrabTarget(bool bSweep = false)
	{
		__SnapToGrabTarget_Internal(NativePtr, bSweep);
	}

	public bool ShouldEnterArrive()
	{
		return __ShouldEnterArrive_Internal(NativePtr);
	}

	public void SetPhase(EKuroBudClimbingPhase InPhase)
	{
		__SetPhase_Internal(NativePtr, InPhase);
	}

	public unsafe void SetGrabTarget(in FTransformDouble InNextGrabPointWorld, EKuroBudClimbingHandType InNextHandType, bool bFirst)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = InNextGrabPointWorld;
		__SetGrabTarget_Internal(NativePtr, in reference, InNextHandType, bFirst);
	}

	public unsafe void SetFloatingTarget(in FQuat InTargetQuat, float InRemainingDistance)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InTargetQuat;
		__SetFloatingTarget_Internal(NativePtr, in reference, InRemainingDistance);
	}

	public void SetFloatingInput(float InLeftRight, bool bInPlayerSteering)
	{
		__SetFloatingInput_Internal(NativePtr, InLeftRight, bInPlayerSteering);
	}

	public void SetEnableRotationFixInLaunch(bool bEnable)
	{
		__SetEnableRotationFixInLaunch_Internal(NativePtr, bEnable);
	}

	public bool HasFloatingGuide()
	{
		return __HasFloatingGuide_Internal(NativePtr);
	}

	public float GetSpeedAlpha()
	{
		return __GetSpeedAlpha_Internal(NativePtr);
	}

	public float GetRemainingDistance()
	{
		return __GetRemainingDistance_Internal(NativePtr);
	}

	public float GetPhaseElapsed()
	{
		return __GetPhaseElapsed_Internal(NativePtr);
	}

	public EKuroBudClimbingPhase GetPhase()
	{
		return __GetPhase_Internal(NativePtr);
	}

	public EKuroBudClimbingHandType GetNextHandType()
	{
		return __GetNextHandType_Internal(NativePtr);
	}

	public FVector GetMoveDirectionLocal()
	{
		return __GetMoveDirectionLocal_Internal(NativePtr);
	}

	public FTransform GetGrabPointLocalTransform()
	{
		return __GetGrabPointLocalTransform_Internal(NativePtr);
	}

	public float GetFloatingRoll()
	{
		return __GetFloatingRoll_Internal(NativePtr);
	}

	public float GetFloatingInput()
	{
		return __GetFloatingInput_Internal(NativePtr);
	}

	public float GetFacingErrorYaw()
	{
		return __GetFacingErrorYaw_Internal(NativePtr);
	}

	public float GetCurrentSpeed()
	{
		return __GetCurrentSpeed_Internal(NativePtr);
	}

	public EKuroBudClimbingHandType GetCurrentHandType()
	{
		return __GetCurrentHandType_Internal(NativePtr);
	}

	public float GetArriveAlpha()
	{
		return __GetArriveAlpha_Internal(NativePtr);
	}

	public void EnterArrive()
	{
		__EnterArrive_Internal(NativePtr);
	}

	public FTransformDouble D_GetGrabPointWorldTransform()
	{
		return __D_GetGrabPointWorldTransform_Internal(NativePtr);
	}

	public FTransformDouble D_GetCharTargetTransform()
	{
		return __D_GetCharTargetTransform_Internal(NativePtr);
	}

	public FTransformDouble D_GetArriveStartTransform()
	{
		return __D_GetArriveStartTransform_Internal(NativePtr);
	}

	public void ClearFloatingGuide()
	{
		__ClearFloatingGuide_Internal(NativePtr);
	}

	public void ClearDebugGrabPoints()
	{
		__ClearDebugGrabPoints_Internal(NativePtr);
	}

	public unsafe void AddDebugGrabPoint(int InPointId, in FTransformDouble InGrabPointWorld, EKuroBudClimbingHandType InHandType)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = InGrabPointWorld;
		__AddDebugGrabPoint_Internal(NativePtr, InPointId, in reference, InHandType);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SnapToGrabTarget_Internal(nint @this, bool bSweep);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ShouldEnterArrive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPhase_Internal(nint @this, EKuroBudClimbingPhase InPhase);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGrabTarget_Internal(nint @this, in FTransformDouble InNextGrabPointWorld, EKuroBudClimbingHandType InNextHandType, bool bFirst);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFloatingTarget_Internal(nint @this, in FQuat InTargetQuat, float InRemainingDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFloatingInput_Internal(nint @this, float InLeftRight, bool bInPlayerSteering);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableRotationFixInLaunch_Internal(nint @this, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasFloatingGuide_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSpeedAlpha_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRemainingDistance_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetPhaseElapsed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EKuroBudClimbingPhase __GetPhase_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EKuroBudClimbingHandType __GetNextHandType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetMoveDirectionLocal_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetGrabPointLocalTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFloatingRoll_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFloatingInput_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFacingErrorYaw_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentSpeed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EKuroBudClimbingHandType __GetCurrentHandType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetArriveAlpha_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnterArrive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_GetGrabPointWorldTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_GetCharTargetTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_GetArriveStartTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearFloatingGuide_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearDebugGrabPoints_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddDebugGrabPoint_Internal(nint @this, int InPointId, in FTransformDouble InGrabPointWorld, EKuroBudClimbingHandType InHandType);

	static UKuroCustomMovementBudClimbing()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMovement.KuroCustomMovementBudClimbing");
	}

	protected UKuroCustomMovementBudClimbing(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
