#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroAnimInstanceMonster")]
[UnrealStructLayout(2928, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2928)]
public class UKuroAnimInstanceMonster : UKuroAnimInstanceChar, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroAnimInstanceMonster";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_HitBonesList;

	private TArray<FName>? _HitBonesList;

	internal static int __PropertyOffset_SightDirection;

	internal static int __PropertyOffset_SightAlpha;

	internal static int __PropertyOffset_SightDirectionRightAngle;

	internal static int __PropertyOffset_SightDirectionUpAngle;

	internal static int __PropertyOffset_HateLocation;

	internal static int __PropertyOffset_bIsBeingCaptured;

	internal static int __PropertyOffset_bPlayKnockUpAnim;

	internal static int __PropertyOffset_bHeadIKReturnToOrigin;

	internal static int __PropertyOffset_CharacterMoveStateType;

	internal static int __PropertyOffset_CharacterPositionStateType;

	internal static int __PropertyOffset_bAcceptNewHit;

	internal static int __PropertyOffset_bEnterFk;

	internal static int __PropertyOffset_bHitInAir;

	internal static int __PropertyOffset_HitAnimType;

	internal static int __PropertyOffset_UpdateDeltaSeconds;

	internal static int __PropertyOffset_WorldDeltaSeconds;

	internal static int __PropertyOffset_bIdleThreeState;

	internal static int __PropertyOffset_bCommonDebugState;

	internal static int __PropertyOffset_bInAirState;

	internal static int __PropertyOffset_bLowerHalfUniversalFusionState;

	internal static int __PropertyOffset_bInBattleState;

	internal static int __PropertyOffset_bPlayEnterBattleState;

	internal static int __PropertyOffset_bIsFlyMonster;

	internal static int __PropertyOffset_TurnInt;

	public TArray<FName> HitBonesList
	{
		get
		{
			FastCheckIsValid();
			return _HitBonesList ?? (_HitBonesList = new TArray<FName>(NativePtr + __PropertyOffset_HitBonesList, this));
		}
		set
		{
			HitBonesList.CopyAssign(value);
		}
	}

	public unsafe FVector SightDirection
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_SightDirection);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_SightDirection) = value;
		}
	}

	public unsafe float SightAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SightAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SightAlpha) = value;
		}
	}

	public unsafe float SightDirectionRightAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SightDirectionRightAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SightDirectionRightAngle) = value;
		}
	}

	public unsafe float SightDirectionUpAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SightDirectionUpAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SightDirectionUpAngle) = value;
		}
	}

	public unsafe FVector HateLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_HateLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_HateLocation) = value;
		}
	}

	public unsafe bool bIsBeingCaptured
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsBeingCaptured);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsBeingCaptured) = value;
		}
	}

	public unsafe bool bPlayKnockUpAnim
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPlayKnockUpAnim);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPlayKnockUpAnim) = value;
		}
	}

	public unsafe bool bHeadIKReturnToOrigin
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHeadIKReturnToOrigin);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHeadIKReturnToOrigin) = value;
		}
	}

	public unsafe ECharMoveStateType CharacterMoveStateType
	{
		get
		{
			return *(ECharMoveStateType*)(NativePtr + __PropertyOffset_CharacterMoveStateType);
		}
		set
		{
			*(ECharMoveStateType*)(NativePtr + __PropertyOffset_CharacterMoveStateType) = value;
		}
	}

	public unsafe ECharPositionStateType CharacterPositionStateType
	{
		get
		{
			return *(ECharPositionStateType*)(NativePtr + __PropertyOffset_CharacterPositionStateType);
		}
		set
		{
			*(ECharPositionStateType*)(NativePtr + __PropertyOffset_CharacterPositionStateType) = value;
		}
	}

	public unsafe bool bAcceptNewHit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAcceptNewHit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAcceptNewHit) = value;
		}
	}

	public unsafe bool bEnterFk
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnterFk);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnterFk) = value;
		}
	}

	public unsafe bool bHitInAir
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHitInAir);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHitInAir) = value;
		}
	}

	public unsafe int HitAnimType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_HitAnimType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_HitAnimType) = value;
		}
	}

	public unsafe float UpdateDeltaSeconds
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_UpdateDeltaSeconds);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_UpdateDeltaSeconds) = value;
		}
	}

	public unsafe float WorldDeltaSeconds
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WorldDeltaSeconds);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WorldDeltaSeconds) = value;
		}
	}

	public unsafe bool bIdleThreeState
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIdleThreeState);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIdleThreeState) = value;
		}
	}

	public unsafe bool bCommonDebugState
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCommonDebugState);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCommonDebugState) = value;
		}
	}

	public unsafe bool bInAirState
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInAirState);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInAirState) = value;
		}
	}

	public unsafe bool bLowerHalfUniversalFusionState
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLowerHalfUniversalFusionState);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLowerHalfUniversalFusionState) = value;
		}
	}

	public unsafe bool bInBattleState
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInBattleState);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInBattleState) = value;
		}
	}

	public unsafe bool bPlayEnterBattleState
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPlayEnterBattleState);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPlayEnterBattleState) = value;
		}
	}

	public unsafe bool bIsFlyMonster
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsFlyMonster);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsFlyMonster) = value;
		}
	}

	public unsafe int TurnInt
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TurnInt);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TurnInt) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAnimInstanceMonster()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAnimInstanceMonster(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroAnimInstanceMonster()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroAnimInstanceMonster");
	}

	protected UKuroAnimInstanceMonster(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
