#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroCustomMovementFlowerFlying")]
[UnrealStructLayout(528, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 528)]
public class UKuroCustomMovementFlowerFlying : UKuroCustomMovementExtension, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMovement.KuroCustomMovementFlowerFlying";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GravityScale;

	internal static int __PropertyOffset_LocationParams;

	private FKuroFlowerFlyingLocationParams? _LocationParams;

	internal static int __PropertyOffset_FocusParams;

	private FKuroFlowerFlyingFocusParams? _FocusParams;

	internal static int __PropertyOffset_Friction;

	internal static int __PropertyOffset_LateralFriction;

	internal static int __PropertyOffset_LateralDriftSpeed;

	internal static int __PropertyOffset_LateralDriftAcceleration;

	internal static int __PropertyOffset_FlowerFlyingConfigHelper;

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

	public FKuroFlowerFlyingLocationParams LocationParams
	{
		get
		{
			FastCheckIsValid();
			return _LocationParams ?? (_LocationParams = new FKuroFlowerFlyingLocationParams(NativePtr + __PropertyOffset_LocationParams, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroFlowerFlyingLocationParams.StaticStruct(), NativePtr + __PropertyOffset_LocationParams, value.NativePtr);
		}
	}

	public FKuroFlowerFlyingFocusParams FocusParams
	{
		get
		{
			FastCheckIsValid();
			return _FocusParams ?? (_FocusParams = new FKuroFlowerFlyingFocusParams(NativePtr + __PropertyOffset_FocusParams, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroFlowerFlyingFocusParams.StaticStruct(), NativePtr + __PropertyOffset_FocusParams, value.NativePtr);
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

	public unsafe float LateralDriftSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LateralDriftSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LateralDriftSpeed) = value;
		}
	}

	public unsafe float LateralDriftAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LateralDriftAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LateralDriftAcceleration) = value;
		}
	}

	public unsafe UKuroConfigHelperNew? FlowerFlyingConfigHelper
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroConfigHelperNew>((void**)(NativePtr + __PropertyOffset_FlowerFlyingConfigHelper));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FlowerFlyingConfigHelper), value);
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

	public UKuroCustomMovementFlowerFlying()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCustomMovementFlowerFlying(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void SetFacingInput(in FQuat InFacingInput)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InFacingInput;
		__SetFacingInput_Internal(NativePtr, in reference);
	}

	public void SetDirectionInput(in FVector InDirectionInput, bool bInFocusInput = false)
	{
		__SetDirectionInput_Internal(NativePtr, in InDirectionInput, bInFocusInput);
	}

	public bool IsReturningToFloatingHeight()
	{
		return __IsReturningToFloatingHeight_Internal(NativePtr);
	}

	public bool IsFocusInputActive()
	{
		return __IsFocusInputActive_Internal(NativePtr);
	}

	public bool HasGroundBelow()
	{
		return __HasGroundBelow_Internal(NativePtr);
	}

	public FVector GetWindVector()
	{
		return __GetWindVector_Internal(NativePtr);
	}

	public float GetTargetPitchFirst()
	{
		return __GetTargetPitchFirst_Internal(NativePtr);
	}

	public float GetOffsetYawFirst()
	{
		return __GetOffsetYawFirst_Internal(NativePtr);
	}

	public FVector GetInputDirect()
	{
		return __GetInputDirect_Internal(NativePtr);
	}

	public float GetHeightAboveGround()
	{
		return __GetHeightAboveGround_Internal(NativePtr);
	}

	public FQuat GetFacingInput()
	{
		return __GetFacingInput_Internal(NativePtr);
	}

	public FVector GetDirectionInput()
	{
		return __GetDirectionInput_Internal(NativePtr);
	}

	public float GetDeadZoneLow()
	{
		return __GetDeadZoneLow_Internal(NativePtr);
	}

	public float GetDeadZoneHigh()
	{
		return __GetDeadZoneHigh_Internal(NativePtr);
	}

	public float GetCurrentPitch()
	{
		return __GetCurrentPitch_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFacingInput_Internal(nint @this, in FQuat InFacingInput);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDirectionInput_Internal(nint @this, in FVector InDirectionInput, bool bInFocusInput);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsReturningToFloatingHeight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsFocusInputActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasGroundBelow_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetWindVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTargetPitchFirst_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetOffsetYawFirst_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetInputDirect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetHeightAboveGround_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __GetFacingInput_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetDirectionInput_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDeadZoneLow_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDeadZoneHigh_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentPitch_Internal(nint @this);

	static UKuroCustomMovementFlowerFlying()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMovement.KuroCustomMovementFlowerFlying");
	}

	protected UKuroCustomMovementFlowerFlying(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
