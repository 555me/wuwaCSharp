#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFauxPhysics.KuroFauxPhysicsTrackTargetComponent")]
[UnrealStructLayout(912, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 912)]
public class UKuroFauxPhysicsTrackTargetComponent : UKuroFauxPhysicsComponentBase, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 52)]
	protected ref struct __CustomGetDirection_FunctionParams
	{
		[FieldOffset(0)]
		public FVector PosA;

		[FieldOffset(12)]
		public FVector VelA;

		[FieldOffset(24)]
		public FVector PosB;

		[FieldOffset(36)]
		public float SpeedB;

		[FieldOffset(40)]
		public FVector __Result;
	}

	public new const string __ObjectPath = "/Script/KuroFauxPhysics.KuroFauxPhysicsTrackTargetComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PredictionFactor;

	internal static int __PropertyOffset_InitLinearSpeed;

	internal static int __PropertyOffset_StopTrackTargetDistance;

	internal static int __PropertyOffset_OnStopTrackTarget;

	private FOnStopTrackTarget? _OnStopTrackTarget;

	internal static int __PropertyOffset_CurrentLinearVelocity;

	internal static int __PropertyOffset_MinTimeToIntercept;

	internal static int __PropertyOffset_MaxTimeToIntercept;

	internal static int __PropertyOffset_ForwardOffsetRatio;

	internal static int __PropertyOffset_TrackMethod;

	public unsafe float PredictionFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PredictionFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PredictionFactor) = value;
		}
	}

	public unsafe float InitLinearSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InitLinearSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InitLinearSpeed) = value;
		}
	}

	public unsafe float StopTrackTargetDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StopTrackTargetDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StopTrackTargetDistance) = value;
		}
	}

	public FOnStopTrackTarget OnStopTrackTarget
	{
		get
		{
			FastCheckIsValid();
			return _OnStopTrackTarget ?? (_OnStopTrackTarget = new FOnStopTrackTarget(NativePtr + __PropertyOffset_OnStopTrackTarget, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStopTrackTarget, value?.NativePtr ?? 0);
		}
	}

	public unsafe FVector CurrentLinearVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_CurrentLinearVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_CurrentLinearVelocity) = value;
		}
	}

	public unsafe float MinTimeToIntercept
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinTimeToIntercept);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinTimeToIntercept) = value;
		}
	}

	public unsafe float MaxTimeToIntercept
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxTimeToIntercept);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxTimeToIntercept) = value;
		}
	}

	public unsafe float ForwardOffsetRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ForwardOffsetRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ForwardOffsetRatio) = value;
		}
	}

	public unsafe ETrackMethod TrackMethod
	{
		get
		{
			return *(ETrackMethod*)(NativePtr + __PropertyOffset_TrackMethod);
		}
		set
		{
			*(ETrackMethod*)(NativePtr + __PropertyOffset_TrackMethod) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroFauxPhysicsTrackTargetComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroFauxPhysicsTrackTargetComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StartTrackTarget(APawn? Target)
	{
		__StartTrackTarget_Internal(NativePtr, Target?.NativePtr ?? IntPtr.Zero);
	}

	public virtual FVector CustomGetDirection(in FVector PosA, in FVector VelA, in FVector PosB, float SpeedB)
	{
		return __CustomGetDirection_Internal(NativePtr, in PosA, in VelA, in PosB, SpeedB);
	}

	protected virtual FVector CustomGetDirection_Implementation(in FVector PosA, in FVector VelA, in FVector PosB, float SpeedB)
	{
		return __CustomGetDirection_Implementation_Internal(NativePtr, in PosA, in VelA, in PosB, SpeedB);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartTrackTarget_Internal(nint @this, nint Target);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __CustomGetDirection_Internal(nint @this, in FVector PosA, in FVector VelA, in FVector PosB, float SpeedB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __CustomGetDirection_Implementation_Internal(nint @this, in FVector PosA, in FVector VelA, in FVector PosB, float SpeedB);

	static UKuroFauxPhysicsTrackTargetComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFauxPhysics.KuroFauxPhysicsTrackTargetComponent");
	}

	protected UKuroFauxPhysicsTrackTargetComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
