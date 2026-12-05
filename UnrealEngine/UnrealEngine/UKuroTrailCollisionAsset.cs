#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplayInterface.KuroTrailCollisionAsset")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UKuroTrailCollisionAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplayInterface.KuroTrailCollisionAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StepDistance;

	internal static int __PropertyOffset_StepInterval;

	internal static int __PropertyOffset_HalfWidth;

	internal static int __PropertyOffset_HalfHeight;

	internal static int __PropertyOffset_PaddingAlong;

	internal static int __PropertyOffset_TTLSeconds;

	internal static int __PropertyOffset_MaxSegments;

	internal static int __PropertyOffset_CollisionProfileName;

	private FCollisionProfileName? _CollisionProfileName;

	internal static int __PropertyOffset_bGenerateOverlapEvents;

	internal static byte __PropertyMask_bGenerateOverlapEvents;

	internal static int __PropertyOffset_bKuroOverlapNotify;

	internal static byte __PropertyMask_bKuroOverlapNotify;

	internal static int __PropertyOffset_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap;

	internal static byte __PropertyMask_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap;

	internal static int __PropertyOffset_bKuroPassiveCollision;

	internal static byte __PropertyMask_bKuroPassiveCollision;

	internal static int __PropertyOffset_bIgnoreOwner;

	internal static byte __PropertyMask_bIgnoreOwner;

	internal static int __PropertyOffset_Mobility;

	internal static int __PropertyOffset_TeleportDistance;

	internal static int __PropertyOffset_bMergeCollinear;

	internal static byte __PropertyMask_bMergeCollinear;

	internal static int __PropertyOffset_MergeAngleDeg;

	internal static int __PropertyOffset_MergeGapMax;

	internal static int __PropertyOffset_bDrawDebug;

	internal static byte __PropertyMask_bDrawDebug;

	internal static int __PropertyOffset_DebugColor;

	internal static int __PropertyOffset_DebugMergedColor;

	public unsafe float StepDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepDistance) = value;
		}
	}

	public unsafe float StepInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StepInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StepInterval) = value;
		}
	}

	public unsafe float HalfWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HalfWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HalfWidth) = value;
		}
	}

	public unsafe float HalfHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HalfHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HalfHeight) = value;
		}
	}

	public unsafe float PaddingAlong
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PaddingAlong);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PaddingAlong) = value;
		}
	}

	public unsafe float TTLSeconds
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TTLSeconds);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TTLSeconds) = value;
		}
	}

	public unsafe int MaxSegments
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxSegments);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxSegments) = value;
		}
	}

	public FCollisionProfileName CollisionProfileName
	{
		get
		{
			FastCheckIsValid();
			return _CollisionProfileName ?? (_CollisionProfileName = new FCollisionProfileName(NativePtr + __PropertyOffset_CollisionProfileName, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FCollisionProfileName.StaticStruct(), NativePtr + __PropertyOffset_CollisionProfileName, value.NativePtr);
		}
	}

	public unsafe bool bGenerateOverlapEvents
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGenerateOverlapEvents) & __PropertyMask_bGenerateOverlapEvents) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGenerateOverlapEvents) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGenerateOverlapEvents) & ~__PropertyMask_bGenerateOverlapEvents) | (value ? __PropertyMask_bGenerateOverlapEvents : 0));
		}
	}

	public unsafe bool bKuroOverlapNotify
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroOverlapNotify) & __PropertyMask_bKuroOverlapNotify) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroOverlapNotify) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroOverlapNotify) & ~__PropertyMask_bKuroOverlapNotify) | (value ? __PropertyMask_bKuroOverlapNotify : 0));
		}
	}

	public unsafe bool bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap) & __PropertyMask_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap) & ~__PropertyMask_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap) | (value ? __PropertyMask_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap : 0));
		}
	}

	public unsafe bool bKuroPassiveCollision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroPassiveCollision) & __PropertyMask_bKuroPassiveCollision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroPassiveCollision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroPassiveCollision) & ~__PropertyMask_bKuroPassiveCollision) | (value ? __PropertyMask_bKuroPassiveCollision : 0));
		}
	}

	public unsafe bool bIgnoreOwner
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreOwner) & __PropertyMask_bIgnoreOwner) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreOwner) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreOwner) & ~__PropertyMask_bIgnoreOwner) | (value ? __PropertyMask_bIgnoreOwner : 0));
		}
	}

	public unsafe TEnumAsByte<EComponentMobility> Mobility
	{
		get
		{
			return *(TEnumAsByte<EComponentMobility>*)(NativePtr + __PropertyOffset_Mobility);
		}
		set
		{
			*(TEnumAsByte<EComponentMobility>*)(NativePtr + __PropertyOffset_Mobility) = value;
		}
	}

	public unsafe float TeleportDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TeleportDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TeleportDistance) = value;
		}
	}

	public unsafe bool bMergeCollinear
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bMergeCollinear) & __PropertyMask_bMergeCollinear) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bMergeCollinear) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bMergeCollinear) & ~__PropertyMask_bMergeCollinear) | (value ? __PropertyMask_bMergeCollinear : 0));
		}
	}

	public unsafe float MergeAngleDeg
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MergeAngleDeg);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MergeAngleDeg) = value;
		}
	}

	public unsafe float MergeGapMax
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MergeGapMax);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MergeGapMax) = value;
		}
	}

	public unsafe bool bDrawDebug
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawDebug) & __PropertyMask_bDrawDebug) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawDebug) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawDebug) & ~__PropertyMask_bDrawDebug) | (value ? __PropertyMask_bDrawDebug : 0));
		}
	}

	public unsafe FColor DebugColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_DebugColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_DebugColor) = value;
		}
	}

	public unsafe FColor DebugMergedColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_DebugMergedColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_DebugMergedColor) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroTrailCollisionAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroTrailCollisionAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroTrailCollisionAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplayInterface.KuroTrailCollisionAsset");
	}

	protected UKuroTrailCollisionAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
