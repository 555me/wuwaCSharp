#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRopeEffect.ArcRopeComponent")]
[UnrealStructLayout(2240, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2240)]
public class UArcRopeComponent : USplineComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRopeEffect.ArcRopeComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bContinuousDrive;

	internal static int __PropertyOffset_bResampleUniform;

	internal static int __PropertyOffset_ResampleSegmentCount;

	internal static int __PropertyOffset_bReinitOnReplay;

	internal static int __PropertyOffset_ReinitGapThreshold;

	internal static int __PropertyOffset_bSimpleWhipMode;

	internal static int __PropertyOffset_WhipStraightenStiffness;

	internal static int __PropertyOffset_WhipSwing;

	internal static int __PropertyOffset_WhipSmoothing;

	internal static int __PropertyOffset_WhipSmoothingIterations;

	internal static int __PropertyOffset_WhipSag;

	internal static int __PropertyOffset_WhipStartDirInfluence;

	internal static int __PropertyOffset_WhipEndDirInfluence;

	internal static int __PropertyOffset_bEnablePhysics;

	internal static int __PropertyOffset_bPinStart;

	internal static int __PropertyOffset_bPinEnd;

	internal static int __PropertyOffset_Gravity;

	internal static int __PropertyOffset_Damping;

	internal static int __PropertyOffset_ConstraintIterations;

	internal static int __PropertyOffset_Stiffness;

	internal static int __PropertyOffset_BendStiffness;

	internal static int __PropertyOffset_MaxTimeStep;

	internal static int __PropertyOffset_TensionPropagation;

	internal static int __PropertyOffset_TensionStrength;

	internal static int __PropertyOffset_OnRopeInitialized;

	private FOnArcRopeInitialized? _OnRopeInitialized;

	internal static int __PropertyOffset_RopeNiagaraComponent;

	internal static int __PropertyOffset_RestLengths;

	private TArray<float>? _RestLengths;

	internal static int __PropertyOffset_BendRestLengths;

	private TArray<float>? _BendRestLengths;

	internal static int __PropertyOffset_bInitialized;

	public unsafe bool bContinuousDrive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bContinuousDrive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bContinuousDrive) = value;
		}
	}

	public unsafe bool bResampleUniform
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bResampleUniform);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bResampleUniform) = value;
		}
	}

	public unsafe int ResampleSegmentCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ResampleSegmentCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ResampleSegmentCount) = value;
		}
	}

	public unsafe bool bReinitOnReplay
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bReinitOnReplay);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bReinitOnReplay) = value;
		}
	}

	public unsafe float ReinitGapThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ReinitGapThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ReinitGapThreshold) = value;
		}
	}

	public unsafe bool bSimpleWhipMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSimpleWhipMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSimpleWhipMode) = value;
		}
	}

	public unsafe float WhipStraightenStiffness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WhipStraightenStiffness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WhipStraightenStiffness) = value;
		}
	}

	public unsafe float WhipSwing
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WhipSwing);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WhipSwing) = value;
		}
	}

	public unsafe float WhipSmoothing
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WhipSmoothing);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WhipSmoothing) = value;
		}
	}

	public unsafe int WhipSmoothingIterations
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_WhipSmoothingIterations);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_WhipSmoothingIterations) = value;
		}
	}

	public unsafe float WhipSag
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WhipSag);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WhipSag) = value;
		}
	}

	public unsafe float WhipStartDirInfluence
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WhipStartDirInfluence);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WhipStartDirInfluence) = value;
		}
	}

	public unsafe float WhipEndDirInfluence
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WhipEndDirInfluence);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WhipEndDirInfluence) = value;
		}
	}

	public unsafe bool bEnablePhysics
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnablePhysics);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnablePhysics) = value;
		}
	}

	public unsafe bool bPinStart
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPinStart);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPinStart) = value;
		}
	}

	public unsafe bool bPinEnd
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPinEnd);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPinEnd) = value;
		}
	}

	public unsafe FVector Gravity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Gravity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Gravity) = value;
		}
	}

	public unsafe float Damping
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Damping);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Damping) = value;
		}
	}

	public unsafe int ConstraintIterations
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ConstraintIterations);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ConstraintIterations) = value;
		}
	}

	public unsafe float Stiffness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Stiffness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Stiffness) = value;
		}
	}

	public unsafe float BendStiffness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BendStiffness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BendStiffness) = value;
		}
	}

	public unsafe float MaxTimeStep
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxTimeStep);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxTimeStep) = value;
		}
	}

	public unsafe float TensionPropagation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TensionPropagation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TensionPropagation) = value;
		}
	}

	public unsafe float TensionStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TensionStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TensionStrength) = value;
		}
	}

	public FOnArcRopeInitialized OnRopeInitialized
	{
		get
		{
			FastCheckIsValid();
			return _OnRopeInitialized ?? (_OnRopeInitialized = new FOnArcRopeInitialized(NativePtr + __PropertyOffset_OnRopeInitialized, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnRopeInitialized, value?.NativePtr ?? 0);
		}
	}

	public unsafe UNiagaraComponent? RopeNiagaraComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(NativePtr + __PropertyOffset_RopeNiagaraComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RopeNiagaraComponent), value);
		}
	}

	public TArray<float> RestLengths
	{
		get
		{
			FastCheckIsValid();
			return _RestLengths ?? (_RestLengths = new TArray<float>(NativePtr + __PropertyOffset_RestLengths, this));
		}
		set
		{
			RestLengths.CopyAssign(value);
		}
	}

	public TArray<float> BendRestLengths
	{
		get
		{
			FastCheckIsValid();
			return _BendRestLengths ?? (_BendRestLengths = new TArray<float>(NativePtr + __PropertyOffset_BendRestLengths, this));
		}
		set
		{
			BendRestLengths.CopyAssign(value);
		}
	}

	public unsafe bool bInitialized
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInitialized);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInitialized) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UArcRopeComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UArcRopeComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetupNiagara(UNiagaraSystem? NiagaraAsset, in FVector InitStart, in FVector InitEnd)
	{
		__SetupNiagara_Internal(NativePtr, NiagaraAsset?.NativePtr ?? IntPtr.Zero, in InitStart, in InitEnd);
	}

	public void SetStartPosition(in FVector WorldPosition)
	{
		__SetStartPosition_Internal(NativePtr, in WorldPosition);
	}

	public void SetStartDirection(in FVector WorldDirection)
	{
		__SetStartDirection_Internal(NativePtr, in WorldDirection);
	}

	public void SetEndPosition(in FVector WorldPosition)
	{
		__SetEndPosition_Internal(NativePtr, in WorldPosition);
	}

	public void SetEndpoints(in FVector Start, in FVector End)
	{
		__SetEndpoints_Internal(NativePtr, in Start, in End);
	}

	public void SetEndDirection(in FVector WorldDirection)
	{
		__SetEndDirection_Internal(NativePtr, in WorldDirection);
	}

	public void ResetRope()
	{
		__ResetRope_Internal(NativePtr);
	}

	public bool IsInitialized()
	{
		return __IsInitialized_Internal(NativePtr);
	}

	public int GetParticleCount()
	{
		return __GetParticleCount_Internal(NativePtr);
	}

	public void ApplyDataAsset(UArcRopeDataAsset? DataAsset)
	{
		__ApplyDataAsset_Internal(NativePtr, DataAsset?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetupNiagara_Internal(nint @this, nint NiagaraAsset, in FVector InitStart, in FVector InitEnd);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStartPosition_Internal(nint @this, in FVector WorldPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStartDirection_Internal(nint @this, in FVector WorldDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEndPosition_Internal(nint @this, in FVector WorldPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEndpoints_Internal(nint @this, in FVector Start, in FVector End);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEndDirection_Internal(nint @this, in FVector WorldDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetRope_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsInitialized_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetParticleCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyDataAsset_Internal(nint @this, nint DataAsset);

	static UArcRopeComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRopeEffect.ArcRopeComponent");
	}

	protected UArcRopeComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
