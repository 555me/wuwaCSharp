using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroCustomMovementJetFlight")]
[UnrealStructLayout(416, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 416)]
public class UKuroCustomMovementJetFlight : UKuroCustomMovementExtension, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMovement.KuroCustomMovementJetFlight";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GravityScale;

	internal static int __PropertyOffset_Friction;

	internal static int __PropertyOffset_LateralFriction;

	internal static int __PropertyOffset_StepUpHeight;

	internal static int __PropertyOffset_StepUpTriggerNormalCos;

	internal static int __PropertyOffset_StepUpForwardClearDistance;

	internal static int __PropertyOffset_StepUpSpeed;

	internal static int __PropertyOffset_JetFlightConfigHelper;

	internal static int __PropertyOffset_bDebugLog;

	internal static int __PropertyOffset_bDebugDraw;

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

	public unsafe float Friction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Friction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Friction) = value;
		}
	}

	public unsafe float LateralFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LateralFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LateralFriction) = value;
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

	public unsafe UKuroConfigHelperNew? JetFlightConfigHelper
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroConfigHelperNew>((void**)(NativePtr + __PropertyOffset_JetFlightConfigHelper));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_JetFlightConfigHelper), value);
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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCustomMovementJetFlight()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCustomMovementJetFlight(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetZeroInputPitch(float InZeroInputPitch)
	{
		__SetZeroInputPitch_Internal(NativePtr, InZeroInputPitch);
	}

	public void SetPitch(float InCurrentPitch, float InTargetPitchFirst = -1000f)
	{
		__SetPitch_Internal(NativePtr, InCurrentPitch, InTargetPitchFirst);
	}

	public void SetOffsetYawFirst(float InOffsetYawFirst)
	{
		__SetOffsetYawFirst_Internal(NativePtr, InOffsetYawFirst);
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

	public float GetTargetPitchFirst()
	{
		return __GetTargetPitchFirst_Internal(NativePtr);
	}

	public float GetOffsetYawFirst()
	{
		return __GetOffsetYawFirst_Internal(NativePtr);
	}

	public float GetMaxSpeedByDirection(in FVector WorldDirection)
	{
		return __GetMaxSpeedByDirection_Internal(NativePtr, in WorldDirection);
	}

	public FVector GetInputDirect()
	{
		return __GetInputDirect_Internal(NativePtr);
	}

	public FVector GetInputByDirection(in FVector WorldDirection, float InAngleScale = 30f, bool bClampInput = true)
	{
		return __GetInputByDirection_Internal(NativePtr, in WorldDirection, InAngleScale, bClampInput);
	}

	public FQuat GetFacingInput()
	{
		return __GetFacingInput_Internal(NativePtr);
	}

	public FVector GetDirectionInput()
	{
		return __GetDirectionInput_Internal(NativePtr);
	}

	public float GetCurrentPitch()
	{
		return __GetCurrentPitch_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetZeroInputPitch_Internal(nint @this, float InZeroInputPitch);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPitch_Internal(nint @this, float InCurrentPitch, float InTargetPitchFirst);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOffsetYawFirst_Internal(nint @this, float InOffsetYawFirst);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFacingInput_Internal(nint @this, in FQuat InFacingInput);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDirectionInput_Internal(nint @this, in FVector InDirectionInput);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTargetPitchFirst_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetOffsetYawFirst_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMaxSpeedByDirection_Internal(nint @this, in FVector WorldDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetInputDirect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetInputByDirection_Internal(nint @this, in FVector WorldDirection, float InAngleScale, bool bClampInput);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __GetFacingInput_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetDirectionInput_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentPitch_Internal(nint @this);

	static UKuroCustomMovementJetFlight()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMovement.KuroCustomMovementJetFlight");
	}

	protected UKuroCustomMovementJetFlight(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
