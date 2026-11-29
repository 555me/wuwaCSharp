using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SSkillBehaviorAction.SSkillBehaviorAction")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSkillBehaviorAction : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SSkillBehaviorAction.SSkillBehaviorAction";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ActionType;

	internal static int __PropertyOffset_LocationType;

	internal static int __PropertyOffset_BlackboardKey;

	internal static int __PropertyOffset_LocationForwardType;

	internal static int __PropertyOffset_LocationOffset;

	internal static int __PropertyOffset_Restrict;

	internal static int __PropertyOffset_RestrictType;

	internal static int __PropertyOffset_RestrictDistance;

	internal static int __PropertyOffset_BestSpot;

	internal static int __PropertyOffset_RotationType;

	internal static int __PropertyOffset_DirectionOffset;

	internal static int __PropertyOffset_Cues;

	private TArray<SSkillBehaviorCue>? _Cues;

	internal static int __PropertyOffset_Bullets;

	private TArray<SSkillBehaviorBullet>? _Bullets;

	internal static int __PropertyOffset_Tag;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_BlendInTime;

	internal static int __PropertyOffset_BlendOutTime;

	internal static int __PropertyOffset_BreakBlendOutTime;

	internal static int __PropertyOffset_BlendInCurve;

	private SBaseCurve? _BlendInCurve;

	internal static int __PropertyOffset_BlendOutCurve;

	private SBaseCurve? _BlendOutCurve;

	internal static int __PropertyOffset_CameraEffectiveClientType;

	internal static int __PropertyOffset_CameraModifierConditions;

	private TArray<SCameraModifier_Condition>? _CameraModifierConditions;

	internal static int __PropertyOffset_CameraModifierSettings;

	private SCameraModifier_Settings? _CameraModifierSettings;

	internal static int __PropertyOffset_CameraSequenceSettings;

	private SSequenceCamera_Settings? _CameraSequenceSettings;

	internal static int __PropertyOffset_ResetLockOnCamera;

	internal static int __PropertyOffset_AdditiveRotation;

	internal static int __PropertyOffset_CameraAttachSocket;

	internal static int __PropertyOffset_CameraDetectSocket;

	internal static int __PropertyOffset_ExtraDetectSphereRadius;

	internal static int __PropertyOffset_ExtraSphereLocation;

	internal static int __PropertyOffset_IsShowExtraSphere;

	internal static int __PropertyOffset_BeginMovementMode;

	internal static int __PropertyOffset_EndMovementMode;

	internal static int __PropertyOffset_CollisionResponse;

	internal static int __PropertyOffset_CollisionChannel;

	internal static int __PropertyOffset_CollisionRestore;

	internal static int __PropertyOffset_FollowIndex;

	internal static int __PropertyOffset_SummonSkillId;

	internal static int __PropertyOffset_StopSummonSkill;

	internal static int __PropertyOffset_Strategy;

	internal static int __PropertyOffset_AngleOffsets;

	private TArray<float>? _AngleOffsets;

	internal static int __PropertyOffset_OnGround;

	internal static int __PropertyOffset_GroundOffset;

	internal static int __PropertyOffset_DebugTrace;

	internal static int __PropertyOffset_Navigation;

	internal static int __PropertyOffset_BuffId;

	internal static int __PropertyOffset_BuffTarget;

	internal static int __PropertyOffset_Add;

	internal static int __PropertyOffset_MontageIndex;

	internal static int __PropertyOffset_StartSection;

	internal static int __PropertyOffset_StartTime;

	internal static int __PropertyOffset_UpdateCustomValue;

	private SSkillBehaviorUpdateCustomValue? _UpdateCustomValue;

	internal static int __PropertyOffset_CommonConf;

	internal static int __PropertyOffset_BoneName;

	public unsafe TEnumAsByte<ESkillBehaviorActionType> ActionType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillBehaviorActionType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ActionType), value);
		}
	}

	public unsafe TEnumAsByte<ESkillBehaviorLocationType> LocationType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillBehaviorLocationType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationType), value);
		}
	}

	public unsafe string BlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKey), value);
		}
	}

	public unsafe TEnumAsByte<ESkillBehaviorLocationForwardType> LocationForwardType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillBehaviorLocationForwardType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationForwardType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationForwardType), value);
		}
	}

	public unsafe FVector LocationOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationOffset), value);
		}
	}

	public unsafe bool Restrict
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Restrict);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Restrict) = value;
		}
	}

	public unsafe TEnumAsByte<ESkillBehaviorRestrictType> RestrictType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillBehaviorRestrictType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RestrictType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RestrictType), value);
		}
	}

	public unsafe int RestrictDistance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RestrictDistance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RestrictDistance) = value;
		}
	}

	public unsafe bool BestSpot
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BestSpot);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BestSpot) = value;
		}
	}

	public unsafe TEnumAsByte<ESkillBehaviorRotationType> RotationType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillBehaviorRotationType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationType), value);
		}
	}

	public unsafe float DirectionOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DirectionOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DirectionOffset) = value;
		}
	}

	public TArray<SSkillBehaviorCue> Cues
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Cues ?? (_Cues = new TArray<SSkillBehaviorCue>(((UnrealObject)this).NativePtr + __PropertyOffset_Cues, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSkillBehaviorCue>(Cues, value);
		}
	}

	public TArray<SSkillBehaviorBullet> Bullets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Bullets ?? (_Bullets = new TArray<SSkillBehaviorBullet>(((UnrealObject)this).NativePtr + __PropertyOffset_Bullets, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSkillBehaviorBullet>(Bullets, value);
		}
	}

	public unsafe FGameplayTag Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag), value);
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe float BlendInTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTime) = value;
		}
	}

	public unsafe float BlendOutTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutTime) = value;
		}
	}

	public unsafe float BreakBlendOutTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreakBlendOutTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreakBlendOutTime) = value;
		}
	}

	public SBaseCurve BlendInCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BlendInCurve ?? (_BlendInCurve = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInCurve, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BlendInCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SBaseCurve BlendOutCurve
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BlendOutCurve ?? (_BlendOutCurve = new SBaseCurve(((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutCurve, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SBaseCurve.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_BlendOutCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe TEnumAsByte<ECameraAnsEffectiveClientType> CameraEffectiveClientType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECameraAnsEffectiveClientType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraEffectiveClientType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraEffectiveClientType), value);
		}
	}

	public TArray<SCameraModifier_Condition> CameraModifierConditions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CameraModifierConditions ?? (_CameraModifierConditions = new TArray<SCameraModifier_Condition>(((UnrealObject)this).NativePtr + __PropertyOffset_CameraModifierConditions, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SCameraModifier_Condition>(CameraModifierConditions, value);
		}
	}

	public SCameraModifier_Settings CameraModifierSettings
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CameraModifierSettings ?? (_CameraModifierSettings = new SCameraModifier_Settings(((UnrealObject)this).NativePtr + __PropertyOffset_CameraModifierSettings, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SCameraModifier_Settings.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CameraModifierSettings, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public SSequenceCamera_Settings CameraSequenceSettings
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CameraSequenceSettings ?? (_CameraSequenceSettings = new SSequenceCamera_Settings(((UnrealObject)this).NativePtr + __PropertyOffset_CameraSequenceSettings, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSequenceCamera_Settings.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CameraSequenceSettings, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool ResetLockOnCamera
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetLockOnCamera);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResetLockOnCamera) = value;
		}
	}

	public unsafe FRotator AdditiveRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdditiveRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdditiveRotation), value);
		}
	}

	public unsafe FName CameraAttachSocket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraAttachSocket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraAttachSocket), value);
		}
	}

	public unsafe FName CameraDetectSocket
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraDetectSocket));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraDetectSocket), value);
		}
	}

	public unsafe float ExtraDetectSphereRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraDetectSphereRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraDetectSphereRadius) = value;
		}
	}

	public unsafe FVector ExtraSphereLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraSphereLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExtraSphereLocation), value);
		}
	}

	public unsafe bool IsShowExtraSphere
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShowExtraSphere);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShowExtraSphere) = value;
		}
	}

	public unsafe TEnumAsByte<EMovementMode> BeginMovementMode
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EMovementMode>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeginMovementMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeginMovementMode), value);
		}
	}

	public unsafe TEnumAsByte<EMovementMode> EndMovementMode
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EMovementMode>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndMovementMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndMovementMode), value);
		}
	}

	public unsafe TEnumAsByte<ECollisionResponse> CollisionResponse
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECollisionResponse>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionResponse));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionResponse), value);
		}
	}

	public unsafe TEnumAsByte<ECollisionChannel> CollisionChannel
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECollisionChannel>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionChannel));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionChannel), value);
		}
	}

	public unsafe bool CollisionRestore
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionRestore);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionRestore) = value;
		}
	}

	public unsafe int FollowIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowIndex) = value;
		}
	}

	public unsafe int SummonSkillId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SummonSkillId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SummonSkillId) = value;
		}
	}

	public unsafe bool StopSummonSkill
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopSummonSkill);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_StopSummonSkill) = value;
		}
	}

	public unsafe TEnumAsByte<ESkillBehaviorBestSpotType> Strategy
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillBehaviorBestSpotType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Strategy));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Strategy), value);
		}
	}

	public TArray<float> AngleOffsets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AngleOffsets ?? (_AngleOffsets = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_AngleOffsets, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(AngleOffsets, value);
		}
	}

	public unsafe bool OnGround
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnGround);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OnGround) = value;
		}
	}

	public unsafe int GroundOffset
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundOffset);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundOffset) = value;
		}
	}

	public unsafe bool DebugTrace
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugTrace);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugTrace) = value;
		}
	}

	public unsafe int Navigation
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Navigation);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Navigation) = value;
		}
	}

	public unsafe long BuffId
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffId);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffId) = value;
		}
	}

	public unsafe TEnumAsByte<ESkillBehaviorBuffTargetType> BuffTarget
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESkillBehaviorBuffTargetType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffTarget));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BuffTarget), value);
		}
	}

	public unsafe bool Add
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Add) = value;
		}
	}

	public unsafe int MontageIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontageIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontageIndex) = value;
		}
	}

	public unsafe string StartSection
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartSection));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartSection), value);
		}
	}

	public unsafe float StartTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartTime) = value;
		}
	}

	public SSkillBehaviorUpdateCustomValue UpdateCustomValue
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _UpdateCustomValue ?? (_UpdateCustomValue = new SSkillBehaviorUpdateCustomValue(((UnrealObject)this).NativePtr + __PropertyOffset_UpdateCustomValue, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSkillBehaviorUpdateCustomValue.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_UpdateCustomValue, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TSoftObjectPtr<UPrimaryDataAsset> CommonConf
	{
		get
		{
			return new TSoftObjectPtr<UPrimaryDataAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_CommonConf, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CommonConf, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe FName BoneName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneName), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SSkillBehaviorAction.SSkillBehaviorAction", ref _ScriptStructPtr));
	}

	public SSkillBehaviorAction()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSkillBehaviorAction(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSkillBehaviorAction(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillBehaviorAction(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSkillBehaviorAction(Pointer, MemoryOwner);
	}
}
