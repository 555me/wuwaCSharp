using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroCustomMovementDiving")]
[UnrealStructLayout(304, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 304)]
public class UKuroCustomMovementDiving : UKuroCustomMovementExtension, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMovement.KuroCustomMovementDiving";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AscendInputMultiplier;

	internal static int __PropertyOffset_DescendInputMultiplier;

	internal static int __PropertyOffset_LateralDecreaseRatio;

	internal static int __PropertyOffset_DivingConfigHelper;

	internal static int __PropertyOffset_bIgnoreRootMotion;

	internal static int __PropertyOffset_bDebugLog;

	internal static int __PropertyOffset_bDebugDraw;

	internal static int __PropertyOffset_DebugInputArrowLength;

	public unsafe float AscendInputMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AscendInputMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AscendInputMultiplier) = value;
		}
	}

	public unsafe float DescendInputMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DescendInputMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DescendInputMultiplier) = value;
		}
	}

	public unsafe float LateralDecreaseRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LateralDecreaseRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LateralDecreaseRatio) = value;
		}
	}

	public unsafe UKuroConfigHelperNew? DivingConfigHelper
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroConfigHelperNew>((void**)(NativePtr + __PropertyOffset_DivingConfigHelper));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DivingConfigHelper), value);
		}
	}

	public unsafe bool bIgnoreRootMotion
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreRootMotion);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreRootMotion) = value;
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

	public UKuroCustomMovementDiving()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCustomMovementDiving(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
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

	public FVector GetInputDirect()
	{
		return __GetInputDirect_Internal(NativePtr);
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
	private static extern FVector __GetInputDirect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __GetFacingInput_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetDirectionInput_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentPitch_Internal(nint @this);

	static UKuroCustomMovementDiving()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMovement.KuroCustomMovementDiving");
	}

	protected UKuroCustomMovementDiving(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
