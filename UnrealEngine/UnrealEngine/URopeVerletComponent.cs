#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRopeEffect.RopeVerletComponent")]
[UnrealStructLayout(2144, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2144)]
public class URopeVerletComponent : USplineComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRopeEffect.RopeVerletComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SegmentCount;

	internal static int __PropertyOffset_Gravity;

	internal static int __PropertyOffset_Damping;

	internal static int __PropertyOffset_ConstraintIterations;

	internal static int __PropertyOffset_Stiffness;

	internal static int __PropertyOffset_bPinStart;

	internal static int __PropertyOffset_bPinEnd;

	internal static int __PropertyOffset_bEnablePhysics;

	internal static int __PropertyOffset_MaxTimeStep;

	internal static int __PropertyOffset_VelocityAmplification;

	internal static int __PropertyOffset_QuickStabilizeThreshold;

	internal static int __PropertyOffset_QuickStabilizeDampingMultiplier;

	internal static int __PropertyOffset_TensionPropagation;

	internal static int __PropertyOffset_TensionStrength;

	internal static int __PropertyOffset_bRenderChainLinks;

	internal static int __PropertyOffset_ChainLinkMesh;

	internal static int __PropertyOffset_ChainLinkSpacing;

	internal static int __PropertyOffset_ChainLinkScale;

	internal static int __PropertyOffset_ChainLinkRotationOffset;

	internal static int __PropertyOffset_ChainLinkPositionOffset;

	internal static int __PropertyOffset_bAlternateLinkRotation;

	internal static int __PropertyOffset_AlternateLinkRollDegrees;

	internal static int __PropertyOffset_RestLengths;

	private TArray<float>? _RestLengths;

	internal static int __PropertyOffset_ControlledStartPosition;

	internal static int __PropertyOffset_ControlledEndPosition;

	internal static int __PropertyOffset_ChainInstanceComponent;

	public unsafe int SegmentCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SegmentCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SegmentCount) = value;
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

	public unsafe float VelocityAmplification
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VelocityAmplification);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VelocityAmplification) = value;
		}
	}

	public unsafe float QuickStabilizeThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_QuickStabilizeThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_QuickStabilizeThreshold) = value;
		}
	}

	public unsafe float QuickStabilizeDampingMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_QuickStabilizeDampingMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_QuickStabilizeDampingMultiplier) = value;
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

	public unsafe bool bRenderChainLinks
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderChainLinks);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderChainLinks) = value;
		}
	}

	public unsafe UStaticMesh? ChainLinkMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(NativePtr + __PropertyOffset_ChainLinkMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ChainLinkMesh), value);
		}
	}

	public unsafe float ChainLinkSpacing
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ChainLinkSpacing);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ChainLinkSpacing) = value;
		}
	}

	public unsafe FVector ChainLinkScale
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ChainLinkScale);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ChainLinkScale) = value;
		}
	}

	public unsafe FRotator ChainLinkRotationOffset
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_ChainLinkRotationOffset);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_ChainLinkRotationOffset) = value;
		}
	}

	public unsafe FVector ChainLinkPositionOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ChainLinkPositionOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ChainLinkPositionOffset) = value;
		}
	}

	public unsafe bool bAlternateLinkRotation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAlternateLinkRotation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAlternateLinkRotation) = value;
		}
	}

	public unsafe float AlternateLinkRollDegrees
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AlternateLinkRollDegrees);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AlternateLinkRollDegrees) = value;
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

	public unsafe FVector ControlledStartPosition
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ControlledStartPosition);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ControlledStartPosition) = value;
		}
	}

	public unsafe FVector ControlledEndPosition
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ControlledEndPosition);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ControlledEndPosition) = value;
		}
	}

	public unsafe UInstancedStaticMeshComponent? ChainInstanceComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UInstancedStaticMeshComponent>((void**)(NativePtr + __PropertyOffset_ChainInstanceComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ChainInstanceComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public URopeVerletComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public URopeVerletComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SimulatePhysics(float DeltaTime)
	{
		__SimulatePhysics_Internal(NativePtr, DeltaTime);
	}

	public void SetStartPosition(in FVector WorldPosition)
	{
		__SetStartPosition_Internal(NativePtr, in WorldPosition);
	}

	public void SetParticlePosition(int ParticleIndex, in FVector WorldPosition)
	{
		__SetParticlePosition_Internal(NativePtr, ParticleIndex, in WorldPosition);
	}

	public void SetEndPosition(in FVector WorldPosition)
	{
		__SetEndPosition_Internal(NativePtr, in WorldPosition);
	}

	public void ResetRope()
	{
		__ResetRope_Internal(NativePtr);
	}

	public void RefreshChainInstances()
	{
		__RefreshChainInstances_Internal(NativePtr);
	}

	public void PinParticle(int ParticleIndex, bool bPin = true)
	{
		__PinParticle_Internal(NativePtr, ParticleIndex, bPin);
	}

	public void InitializeVerlet()
	{
		__InitializeVerlet_Internal(NativePtr);
	}

	public FVector GetStartPosition()
	{
		return __GetStartPosition_Internal(NativePtr);
	}

	public int GetParticleCount()
	{
		return __GetParticleCount_Internal(NativePtr);
	}

	public FVector GetEndPosition()
	{
		return __GetEndPosition_Internal(NativePtr);
	}

	public void ApplyDataAsset(URopeVerletDataAsset? DataAsset)
	{
		__ApplyDataAsset_Internal(NativePtr, DataAsset?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SimulatePhysics_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStartPosition_Internal(nint @this, in FVector WorldPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetParticlePosition_Internal(nint @this, int ParticleIndex, in FVector WorldPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEndPosition_Internal(nint @this, in FVector WorldPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetRope_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshChainInstances_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PinParticle_Internal(nint @this, int ParticleIndex, bool bPin);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitializeVerlet_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetStartPosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetParticleCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetEndPosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyDataAsset_Internal(nint @this, nint DataAsset);

	static URopeVerletComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRopeEffect.RopeVerletComponent");
	}

	protected URopeVerletComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
