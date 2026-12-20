using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SplineMeshComponent")]
[UnrealStructLayout(2288, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2288)]
public class USplineMeshComponent : UStaticMeshComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SplineMeshComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SplineUpDir;

	internal static int __PropertyOffset_SplineBoundaryMin;

	internal static int __PropertyOffset_CachedMeshBodySetupGuid;

	internal static int __PropertyOffset_BodySetup;

	internal static int __PropertyOffset_SplineBoundaryMax;

	internal static int __PropertyOffset_bAllowSplineEditingPerInstance;

	internal static byte __PropertyMask_bAllowSplineEditingPerInstance;

	internal static int __PropertyOffset_bSmoothInterpRollScale;

	internal static byte __PropertyMask_bSmoothInterpRollScale;

	internal static int __PropertyOffset_bMeshDirty;

	internal static byte __PropertyMask_bMeshDirty;

	internal static int __PropertyOffset_ForwardAxis;

	internal static int __PropertyOffset_VirtualTextureMainPassMaxDrawDistance;

	public unsafe FVector SplineUpDir
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_SplineUpDir);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_SplineUpDir) = value;
		}
	}

	public unsafe float SplineBoundaryMin
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SplineBoundaryMin);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SplineBoundaryMin) = value;
		}
	}

	public unsafe FGuid CachedMeshBodySetupGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_CachedMeshBodySetupGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_CachedMeshBodySetupGuid) = value;
		}
	}

	public unsafe UBodySetup? BodySetup
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBodySetup>((void**)(NativePtr + __PropertyOffset_BodySetup));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BodySetup), value);
		}
	}

	public unsafe float SplineBoundaryMax
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SplineBoundaryMax);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SplineBoundaryMax) = value;
		}
	}

	public unsafe bool bAllowSplineEditingPerInstance
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowSplineEditingPerInstance) & __PropertyMask_bAllowSplineEditingPerInstance) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowSplineEditingPerInstance) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowSplineEditingPerInstance) & ~__PropertyMask_bAllowSplineEditingPerInstance) | (value ? __PropertyMask_bAllowSplineEditingPerInstance : 0));
		}
	}

	public unsafe bool bSmoothInterpRollScale
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSmoothInterpRollScale) & __PropertyMask_bSmoothInterpRollScale) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSmoothInterpRollScale) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSmoothInterpRollScale) & ~__PropertyMask_bSmoothInterpRollScale) | (value ? __PropertyMask_bSmoothInterpRollScale : 0));
		}
	}

	public unsafe bool bMeshDirty
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bMeshDirty) & __PropertyMask_bMeshDirty) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bMeshDirty) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bMeshDirty) & ~__PropertyMask_bMeshDirty) | (value ? __PropertyMask_bMeshDirty : 0));
		}
	}

	public unsafe TEnumAsByte<ESplineMeshAxis> ForwardAxis
	{
		get
		{
			return *(TEnumAsByte<ESplineMeshAxis>*)(NativePtr + __PropertyOffset_ForwardAxis);
		}
		set
		{
			*(TEnumAsByte<ESplineMeshAxis>*)(NativePtr + __PropertyOffset_ForwardAxis) = value;
		}
	}

	public unsafe float VirtualTextureMainPassMaxDrawDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VirtualTextureMainPassMaxDrawDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VirtualTextureMainPassMaxDrawDistance) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USplineMeshComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USplineMeshComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateMesh()
	{
		__UpdateMesh_Internal(NativePtr);
	}

	public void SetStartTangent(FVector StartTangent, bool bUpdateMesh = true)
	{
		__SetStartTangent_Internal(NativePtr, StartTangent, bUpdateMesh);
	}

	public void SetStartScale(FVector2D? StartScale = null, bool bUpdateMesh = true)
	{
		__SetStartScale_Internal(NativePtr, StartScale ?? new FVector2D
		{
			X = 1f,
			Y = 1f
		}, bUpdateMesh);
	}

	public void SetStartRoll(float StartRoll, bool bUpdateMesh = true)
	{
		__SetStartRoll_Internal(NativePtr, StartRoll, bUpdateMesh);
	}

	public void SetStartPosition(FVector StartPos, bool bUpdateMesh = true)
	{
		__SetStartPosition_Internal(NativePtr, StartPos, bUpdateMesh);
	}

	public void SetStartOffset(FVector2D StartOffset, bool bUpdateMesh = true)
	{
		__SetStartOffset_Internal(NativePtr, StartOffset, bUpdateMesh);
	}

	public void SetStartAndEnd(FVector StartPos, FVector StartTangent, FVector EndPos, FVector EndTangent, bool bUpdateMesh = true)
	{
		__SetStartAndEnd_Internal(NativePtr, StartPos, StartTangent, EndPos, EndTangent, bUpdateMesh);
	}

	public void SetSplineUpDir(in FVector InSplineUpDir, bool bUpdateMesh = true)
	{
		__SetSplineUpDir_Internal(NativePtr, in InSplineUpDir, bUpdateMesh);
	}

	public void SetForwardAxis(ESplineMeshAxis InForwardAxis, bool bUpdateMesh = true)
	{
		__SetForwardAxis_Internal(NativePtr, InForwardAxis, bUpdateMesh);
	}

	public void SetEndTangent(FVector EndTangent, bool bUpdateMesh = true)
	{
		__SetEndTangent_Internal(NativePtr, EndTangent, bUpdateMesh);
	}

	public void SetEndScale(FVector2D? EndScale = null, bool bUpdateMesh = true)
	{
		__SetEndScale_Internal(NativePtr, EndScale ?? new FVector2D
		{
			X = 1f,
			Y = 1f
		}, bUpdateMesh);
	}

	public void SetEndRoll(float EndRoll, bool bUpdateMesh = true)
	{
		__SetEndRoll_Internal(NativePtr, EndRoll, bUpdateMesh);
	}

	public void SetEndPosition(FVector EndPos, bool bUpdateMesh = true)
	{
		__SetEndPosition_Internal(NativePtr, EndPos, bUpdateMesh);
	}

	public void SetEndOffset(FVector2D EndOffset, bool bUpdateMesh = true)
	{
		__SetEndOffset_Internal(NativePtr, EndOffset, bUpdateMesh);
	}

	public void SetBoundaryMin(float InBoundaryMin, bool bUpdateMesh = true)
	{
		__SetBoundaryMin_Internal(NativePtr, InBoundaryMin, bUpdateMesh);
	}

	public void SetBoundaryMax(float InBoundaryMax, bool bUpdateMesh = true)
	{
		__SetBoundaryMax_Internal(NativePtr, InBoundaryMax, bUpdateMesh);
	}

	public FVector GetStartTangent()
	{
		return __GetStartTangent_Internal(NativePtr);
	}

	public FVector2D GetStartScale()
	{
		return __GetStartScale_Internal(NativePtr);
	}

	public float GetStartRoll()
	{
		return __GetStartRoll_Internal(NativePtr);
	}

	public FVector GetStartPosition()
	{
		return __GetStartPosition_Internal(NativePtr);
	}

	public FVector2D GetStartOffset()
	{
		return __GetStartOffset_Internal(NativePtr);
	}

	public FVector GetSplineUpDir()
	{
		return __GetSplineUpDir_Internal(NativePtr);
	}

	public TEnumAsByte<ESplineMeshAxis> GetForwardAxis()
	{
		return __GetForwardAxis_Internal(NativePtr);
	}

	public FVector GetEndTangent()
	{
		return __GetEndTangent_Internal(NativePtr);
	}

	public FVector2D GetEndScale()
	{
		return __GetEndScale_Internal(NativePtr);
	}

	public float GetEndRoll()
	{
		return __GetEndRoll_Internal(NativePtr);
	}

	public FVector GetEndPosition()
	{
		return __GetEndPosition_Internal(NativePtr);
	}

	public FVector2D GetEndOffset()
	{
		return __GetEndOffset_Internal(NativePtr);
	}

	public float GetBoundaryMin()
	{
		return __GetBoundaryMin_Internal(NativePtr);
	}

	public float GetBoundaryMax()
	{
		return __GetBoundaryMax_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateMesh_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStartTangent_Internal(nint @this, FVector StartTangent, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStartScale_Internal(nint @this, FVector2D StartScale, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStartRoll_Internal(nint @this, float StartRoll, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStartPosition_Internal(nint @this, FVector StartPos, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStartOffset_Internal(nint @this, FVector2D StartOffset, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStartAndEnd_Internal(nint @this, FVector StartPos, FVector StartTangent, FVector EndPos, FVector EndTangent, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSplineUpDir_Internal(nint @this, in FVector InSplineUpDir, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForwardAxis_Internal(nint @this, TEnumAsByte<ESplineMeshAxis> InForwardAxis, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEndTangent_Internal(nint @this, FVector EndTangent, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEndScale_Internal(nint @this, FVector2D EndScale, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEndRoll_Internal(nint @this, float EndRoll, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEndPosition_Internal(nint @this, FVector EndPos, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEndOffset_Internal(nint @this, FVector2D EndOffset, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoundaryMin_Internal(nint @this, float InBoundaryMin, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoundaryMax_Internal(nint @this, float InBoundaryMax, bool bUpdateMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetStartTangent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetStartScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetStartRoll_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetStartPosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetStartOffset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetSplineUpDir_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ESplineMeshAxis> __GetForwardAxis_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetEndTangent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetEndScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetEndRoll_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetEndPosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetEndOffset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetBoundaryMin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetBoundaryMax_Internal(nint @this);

	static USplineMeshComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SplineMeshComponent");
	}

	protected USplineMeshComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
