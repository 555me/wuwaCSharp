using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishFollowOverrides")]
[UnrealStructLayout(120, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 120)]
public class FKuroNiagaraFishFollowOverrides : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishFollowOverrides";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bOverride_MaxSpeed;

	internal static int __PropertyOffset_MaxSpeed;

	internal static int __PropertyOffset_bOverride_Strength;

	internal static int __PropertyOffset_Strength;

	internal static int __PropertyOffset_bOverride_Extent;

	internal static int __PropertyOffset_Extent;

	internal static int __PropertyOffset_bOverride_ArrivalSoftness;

	internal static int __PropertyOffset_ArrivalSoftness;

	internal static int __PropertyOffset_bOverride_StopWhenTooFar;

	internal static int __PropertyOffset_bStopWhenTooFar;

	internal static int __PropertyOffset_bOverride_MaxDistance;

	internal static int __PropertyOffset_MaxDistance;

	internal static int __PropertyOffset_bOverride_GraceTime;

	internal static int __PropertyOffset_GraceTime;

	internal static int __PropertyOffset_bOverride_FleeWhileFollowing;

	internal static int __PropertyOffset_bFleeWhileFollowing;

	internal static int __PropertyOffset_bOverride_RearFormation;

	internal static int __PropertyOffset_bRearFormation;

	internal static int __PropertyOffset_bOverride_FormationWidth;

	internal static int __PropertyOffset_FormationWidth;

	internal static int __PropertyOffset_bOverride_FormationLength;

	internal static int __PropertyOffset_FormationLength;

	internal static int __PropertyOffset_bOverride_FormationHeight;

	internal static int __PropertyOffset_FormationHeight;

	internal static int __PropertyOffset_bOverride_FormationDistance;

	internal static int __PropertyOffset_FormationDistance;

	internal static int __PropertyOffset_bOverride_AdaptiveFollow;

	internal static int __PropertyOffset_bAdaptiveFollow;

	internal static int __PropertyOffset_bOverride_Offset;

	internal static int __PropertyOffset_Offset;

	internal static int __PropertyOffset_bOverride_OffsetInTargetSpace;

	internal static int __PropertyOffset_bOffsetInTargetSpace;

	internal static int __PropertyOffset_bOverride_RejoinDistance;

	internal static int __PropertyOffset_RejoinDistance;

	internal static int __PropertyOffset_bOverride_AutoRejoinTarget;

	internal static int __PropertyOffset_bAutoRejoinTarget;

	public unsafe bool bOverride_MaxSpeed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_MaxSpeed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_MaxSpeed) = value;
		}
	}

	public unsafe float MaxSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSpeed) = value;
		}
	}

	public unsafe bool bOverride_Strength
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_Strength);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_Strength) = value;
		}
	}

	public unsafe float Strength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Strength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Strength) = value;
		}
	}

	public unsafe bool bOverride_Extent
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_Extent);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_Extent) = value;
		}
	}

	public unsafe FVector Extent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Extent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Extent) = value;
		}
	}

	public unsafe bool bOverride_ArrivalSoftness
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_ArrivalSoftness);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_ArrivalSoftness) = value;
		}
	}

	public unsafe float ArrivalSoftness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ArrivalSoftness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ArrivalSoftness) = value;
		}
	}

	public unsafe bool bOverride_StopWhenTooFar
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_StopWhenTooFar);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_StopWhenTooFar) = value;
		}
	}

	public unsafe bool bStopWhenTooFar
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStopWhenTooFar);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStopWhenTooFar) = value;
		}
	}

	public unsafe bool bOverride_MaxDistance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_MaxDistance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_MaxDistance) = value;
		}
	}

	public unsafe float MaxDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDistance) = value;
		}
	}

	public unsafe bool bOverride_GraceTime
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_GraceTime);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_GraceTime) = value;
		}
	}

	public unsafe float GraceTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GraceTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GraceTime) = value;
		}
	}

	public unsafe bool bOverride_FleeWhileFollowing
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_FleeWhileFollowing);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_FleeWhileFollowing) = value;
		}
	}

	public unsafe bool bFleeWhileFollowing
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFleeWhileFollowing);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFleeWhileFollowing) = value;
		}
	}

	public unsafe bool bOverride_RearFormation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_RearFormation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_RearFormation) = value;
		}
	}

	public unsafe bool bRearFormation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRearFormation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRearFormation) = value;
		}
	}

	public unsafe bool bOverride_FormationWidth
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_FormationWidth);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_FormationWidth) = value;
		}
	}

	public unsafe float FormationWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FormationWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FormationWidth) = value;
		}
	}

	public unsafe bool bOverride_FormationLength
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_FormationLength);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_FormationLength) = value;
		}
	}

	public unsafe float FormationLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FormationLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FormationLength) = value;
		}
	}

	public unsafe bool bOverride_FormationHeight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_FormationHeight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_FormationHeight) = value;
		}
	}

	public unsafe float FormationHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FormationHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FormationHeight) = value;
		}
	}

	public unsafe bool bOverride_FormationDistance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_FormationDistance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_FormationDistance) = value;
		}
	}

	public unsafe float FormationDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FormationDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FormationDistance) = value;
		}
	}

	public unsafe bool bOverride_AdaptiveFollow
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_AdaptiveFollow);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_AdaptiveFollow) = value;
		}
	}

	public unsafe bool bAdaptiveFollow
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAdaptiveFollow);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAdaptiveFollow) = value;
		}
	}

	public unsafe bool bOverride_Offset
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_Offset);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_Offset) = value;
		}
	}

	public unsafe FVector Offset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Offset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Offset) = value;
		}
	}

	public unsafe bool bOverride_OffsetInTargetSpace
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_OffsetInTargetSpace);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_OffsetInTargetSpace) = value;
		}
	}

	public unsafe bool bOffsetInTargetSpace
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOffsetInTargetSpace);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOffsetInTargetSpace) = value;
		}
	}

	public unsafe bool bOverride_RejoinDistance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_RejoinDistance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_RejoinDistance) = value;
		}
	}

	public unsafe float RejoinDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RejoinDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RejoinDistance) = value;
		}
	}

	public unsafe bool bOverride_AutoRejoinTarget
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_AutoRejoinTarget);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_AutoRejoinTarget) = value;
		}
	}

	public unsafe bool bAutoRejoinTarget
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoRejoinTarget);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoRejoinTarget) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishFollowOverrides", ref _ScriptStructPtr);
	}

	public FKuroNiagaraFishFollowOverrides()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroNiagaraFishFollowOverrides(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroNiagaraFishFollowOverrides(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroNiagaraFishFollowOverrides(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroNiagaraFishFollowOverrides(Pointer, MemoryOwner);
	}
}
