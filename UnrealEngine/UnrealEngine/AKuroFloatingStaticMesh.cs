#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroFloatingStaticMesh")]
[UnrealStructLayout(2448, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2448)]
public class AKuroFloatingStaticMesh : AKuroGameBudgetBlueprintActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroFloatingStaticMesh";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BindingActor;

	internal static int __PropertyOffset_Movement;

	internal static int __PropertyOffset_Frequency;

	internal static int __PropertyOffset_MovementCurve;

	private FKuroCurveVector? _MovementCurve;

	internal static int __PropertyOffset_RotateCenter;

	internal static int __PropertyOffset_Rotation;

	internal static int __PropertyOffset_UseRotationRange;

	internal static int __PropertyOffset_RotationRangeX;

	internal static int __PropertyOffset_RotationRangeY;

	internal static int __PropertyOffset_RotationRangeZ;

	internal static int __PropertyOffset_RotationAlphaCurve;

	private FKuroCurveFloat? _RotationAlphaCurve;

	internal static int __PropertyOffset_RotationFrequency;

	internal static int __PropertyOffset_CurvePhaseOffset;

	internal static int __PropertyOffset_UseNullMesh;

	internal static int __PropertyOffset_StaticMesh;

	internal static int __PropertyOffset_TickFactorScale;

	internal static int __PropertyOffset_bEnableSequenceControl;

	internal static int __PropertyOffset_bEnableSequenceFullControl;

	internal static int __PropertyOffset_TimeScale;

	internal static int __PropertyOffset_MovementBias;

	internal static int __PropertyOffset_RotationBias;

	internal static int __PropertyOffset_CachedBounding;

	internal static int __PropertyOffset_bHideLogicallyOnBeginPlay;

	internal static byte __PropertyMask_bHideLogicallyOnBeginPlay;

	internal static int __PropertyOffset_bUseMaxDistanceToDisableCollision;

	internal static byte __PropertyMask_bUseMaxDistanceToDisableCollision;

	internal static int __PropertyOffset_SyncHiddenStateToChildren;

	public unsafe AKuroFloatingStaticMesh? BindingActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AKuroFloatingStaticMesh>((void**)(NativePtr + __PropertyOffset_BindingActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BindingActor), value);
		}
	}

	public unsafe FVector Movement
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Movement);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Movement) = value;
		}
	}

	public unsafe float Frequency
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Frequency);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Frequency) = value;
		}
	}

	public FKuroCurveVector MovementCurve
	{
		get
		{
			FastCheckIsValid();
			return _MovementCurve ?? (_MovementCurve = new FKuroCurveVector(NativePtr + __PropertyOffset_MovementCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_MovementCurve, value.NativePtr);
		}
	}

	public unsafe FVector RotateCenter
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_RotateCenter);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_RotateCenter) = value;
		}
	}

	public unsafe FRotator Rotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_Rotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_Rotation) = value;
		}
	}

	public unsafe bool UseRotationRange
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseRotationRange);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseRotationRange) = value;
		}
	}

	public unsafe FFloatRange RotationRangeX
	{
		get
		{
			return *(FFloatRange*)(NativePtr + __PropertyOffset_RotationRangeX);
		}
		set
		{
			*(FFloatRange*)(NativePtr + __PropertyOffset_RotationRangeX) = value;
		}
	}

	public unsafe FFloatRange RotationRangeY
	{
		get
		{
			return *(FFloatRange*)(NativePtr + __PropertyOffset_RotationRangeY);
		}
		set
		{
			*(FFloatRange*)(NativePtr + __PropertyOffset_RotationRangeY) = value;
		}
	}

	public unsafe FFloatRange RotationRangeZ
	{
		get
		{
			return *(FFloatRange*)(NativePtr + __PropertyOffset_RotationRangeZ);
		}
		set
		{
			*(FFloatRange*)(NativePtr + __PropertyOffset_RotationRangeZ) = value;
		}
	}

	public FKuroCurveFloat RotationAlphaCurve
	{
		get
		{
			FastCheckIsValid();
			return _RotationAlphaCurve ?? (_RotationAlphaCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_RotationAlphaCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_RotationAlphaCurve, value.NativePtr);
		}
	}

	public unsafe float RotationFrequency
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotationFrequency);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotationFrequency) = value;
		}
	}

	public unsafe float CurvePhaseOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurvePhaseOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurvePhaseOffset) = value;
		}
	}

	public unsafe bool UseNullMesh
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseNullMesh);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseNullMesh) = value;
		}
	}

	public unsafe UStaticMesh? StaticMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(NativePtr + __PropertyOffset_StaticMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StaticMesh), value);
		}
	}

	public unsafe float TickFactorScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TickFactorScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TickFactorScale) = value;
		}
	}

	public unsafe bool bEnableSequenceControl
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableSequenceControl);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableSequenceControl) = value;
		}
	}

	public unsafe bool bEnableSequenceFullControl
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableSequenceFullControl);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableSequenceFullControl) = value;
		}
	}

	public unsafe float TimeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TimeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TimeScale) = value;
		}
	}

	public unsafe FVector MovementBias
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_MovementBias);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_MovementBias) = value;
		}
	}

	public unsafe FVector RotationBias
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_RotationBias);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_RotationBias) = value;
		}
	}

	public unsafe FBoxSphereBounds CachedBounding
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_CachedBounding);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_CachedBounding) = value;
		}
	}

	public unsafe bool bHideLogicallyOnBeginPlay
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHideLogicallyOnBeginPlay) & __PropertyMask_bHideLogicallyOnBeginPlay) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHideLogicallyOnBeginPlay) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHideLogicallyOnBeginPlay) & ~__PropertyMask_bHideLogicallyOnBeginPlay) | (value ? __PropertyMask_bHideLogicallyOnBeginPlay : 0));
		}
	}

	public unsafe bool bUseMaxDistanceToDisableCollision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseMaxDistanceToDisableCollision) & __PropertyMask_bUseMaxDistanceToDisableCollision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseMaxDistanceToDisableCollision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseMaxDistanceToDisableCollision) & ~__PropertyMask_bUseMaxDistanceToDisableCollision) | (value ? __PropertyMask_bUseMaxDistanceToDisableCollision : 0));
		}
	}

	public unsafe bool SyncHiddenStateToChildren
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_SyncHiddenStateToChildren);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_SyncHiddenStateToChildren) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroFloatingStaticMesh()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroFloatingStaticMesh(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetLogicallyShow(ECollisionEnabled Type)
	{
		__SetLogicallyShow_Internal(NativePtr, Type);
	}

	public void SetLogicallyHidden()
	{
		__SetLogicallyHidden_Internal(NativePtr);
	}

	public void RecaptureBindingOffset()
	{
		__RecaptureBindingOffset_Internal(NativePtr);
	}

	public bool GetLogicallyShow()
	{
		return __GetLogicallyShow_Internal(NativePtr);
	}

	public void CalculateBounds()
	{
		__CalculateBounds_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLogicallyShow_Internal(nint @this, TEnumAsByte<ECollisionEnabled> Type);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLogicallyHidden_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RecaptureBindingOffset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetLogicallyShow_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CalculateBounds_Internal(nint @this);

	static AKuroFloatingStaticMesh()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroFloatingStaticMesh");
	}

	protected AKuroFloatingStaticMesh(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
