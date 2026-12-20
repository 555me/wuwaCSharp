#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroCustomMovementHover")]
[UnrealStructLayout(288, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 288)]
public class UKuroCustomMovementHover : UKuroCustomMovementExtension, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMovement.KuroCustomMovementHover";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Plane;

	private FKuroHoverPhysicsParams? _Plane;

	internal static int __PropertyOffset_Ascend;

	private FKuroHoverPhysicsParams? _Ascend;

	internal static int __PropertyOffset_Descend;

	private FKuroHoverPhysicsParams? _Descend;

	internal static int __PropertyOffset_LateralDamping;

	internal static int __PropertyOffset_PlaneMoveMode;

	internal static int __PropertyOffset_StepUpHeight;

	internal static int __PropertyOffset_StepUpTriggerNormalCos;

	internal static int __PropertyOffset_StepUpForwardClearDistance;

	internal static int __PropertyOffset_StepUpSpeed;

	internal static int __PropertyOffset_HoverConfigHelper;

	internal static int __PropertyOffset_bDebugLog;

	internal static int __PropertyOffset_bDebugDraw;

	internal static int __PropertyOffset_DebugInputArrowLength;

	public FKuroHoverPhysicsParams Plane
	{
		get
		{
			FastCheckIsValid();
			return _Plane ?? (_Plane = new FKuroHoverPhysicsParams(NativePtr + __PropertyOffset_Plane, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroHoverPhysicsParams.StaticStruct(), NativePtr + __PropertyOffset_Plane, value.NativePtr);
		}
	}

	public FKuroHoverPhysicsParams Ascend
	{
		get
		{
			FastCheckIsValid();
			return _Ascend ?? (_Ascend = new FKuroHoverPhysicsParams(NativePtr + __PropertyOffset_Ascend, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroHoverPhysicsParams.StaticStruct(), NativePtr + __PropertyOffset_Ascend, value.NativePtr);
		}
	}

	public FKuroHoverPhysicsParams Descend
	{
		get
		{
			FastCheckIsValid();
			return _Descend ?? (_Descend = new FKuroHoverPhysicsParams(NativePtr + __PropertyOffset_Descend, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroHoverPhysicsParams.StaticStruct(), NativePtr + __PropertyOffset_Descend, value.NativePtr);
		}
	}

	public unsafe float LateralDamping
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LateralDamping);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LateralDamping) = value;
		}
	}

	public unsafe EKuroHoverPlaneMoveMode PlaneMoveMode
	{
		get
		{
			return *(EKuroHoverPlaneMoveMode*)(NativePtr + __PropertyOffset_PlaneMoveMode);
		}
		set
		{
			*(EKuroHoverPlaneMoveMode*)(NativePtr + __PropertyOffset_PlaneMoveMode) = value;
		}
	}

	public unsafe float StepUpHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepUpHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepUpHeight) = value;
		}
	}

	public unsafe float StepUpTriggerNormalCos
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepUpTriggerNormalCos);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepUpTriggerNormalCos) = value;
		}
	}

	public unsafe float StepUpForwardClearDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepUpForwardClearDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepUpForwardClearDistance) = value;
		}
	}

	public unsafe float StepUpSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepUpSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepUpSpeed) = value;
		}
	}

	public unsafe UKuroConfigHelperNew? HoverConfigHelper
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroConfigHelperNew>((void**)(NativePtr + __PropertyOffset_HoverConfigHelper));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_HoverConfigHelper), value);
		}
	}

	public unsafe bool bDebugLog
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDebugLog);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDebugLog) = value;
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

	public unsafe float DebugInputArrowLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DebugInputArrowLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DebugInputArrowLength) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCustomMovementHover()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCustomMovementHover(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void SetFacingInput(in FQuat InFacingInput)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InFacingInput;
		__SetFacingInput_Internal(NativePtr, in reference);
	}

	public void SetDirectionInput(in FVector InDirectionInput)
	{
		__SetDirectionInput_Internal(NativePtr, in InDirectionInput);
	}

	public FQuat GetFacingInput()
	{
		return __GetFacingInput_Internal(NativePtr);
	}

	public FVector GetDirectionInput()
	{
		return __GetDirectionInput_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFacingInput_Internal(nint @this, in FQuat InFacingInput);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDirectionInput_Internal(nint @this, in FVector InDirectionInput);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __GetFacingInput_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetDirectionInput_Internal(nint @this);

	static UKuroCustomMovementHover()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMovement.KuroCustomMovementHover");
	}

	protected UKuroCustomMovementHover(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
