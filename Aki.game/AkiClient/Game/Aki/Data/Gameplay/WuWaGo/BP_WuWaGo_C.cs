using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Gameplay.WuWaGo;

[UnrealObjectPath("/Game/Aki/Data/Gameplay/WuWaGo/BP_WuWaGo.BP_WuWaGo_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_WuWaGo_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Gameplay/WuWaGo/BP_WuWaGo.BP_WuWaGo_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MainControlClass;

	internal static int __PropertyOffset_StaticMonsterClass;

	internal static int __PropertyOffset_MoveMonsterClass;

	internal static int __PropertyOffset_SingleGridSize;

	internal static int __PropertyOffset_SingleLinkGridMaterial;

	internal static int __PropertyOffset_RightAngleLinkGridMaterial;

	internal static int __PropertyOffset_StraightLinkGridMaterial;

	internal static int __PropertyOffset_ThreeLinkGridMaterial;

	internal static int __PropertyOffset_AllLinkGridMaterial;

	internal static int __PropertyOffset_StaticMonsterAnim;

	private SWuWaGoRoleAnim? _StaticMonsterAnim;

	internal static int __PropertyOffset_MoveMonsterAnimationBlueprint;

	internal static int __PropertyOffset_MoveMonsterAnim;

	private SWuWaGoRoleAnim? _MoveMonsterAnim;

	internal static int __PropertyOffset_MainControlAnimationBlueprint;

	internal static int __PropertyOffset_MainControlAnim;

	private SWuWaGoRoleAnim? _MainControlAnim;

	internal static int __PropertyOffset_GridHoverRedArrowEffect;

	internal static int __PropertyOffset_GridHoverEffect;

	internal static int __PropertyOffset_StartPositionGridEffect;

	internal static int __PropertyOffset_EndPositionGridEffect;

	internal static int __PropertyOffset_CanMoveGridTipsMaterial1;

	internal static int __PropertyOffset_CanMoveGridTipsMaterial2;

	internal static int __PropertyOffset_CanMoveGridTipsMaterial3;

	internal static int __PropertyOffset_StaticMonsterAttackRangeEffect;

	internal static int __PropertyOffset_MoveMonsterAttackRangeEffect;

	internal static int __PropertyOffset_TipButtonShowDeadCount;

	internal static int __PropertyOffset_SwipeMinPixelDistance;

	internal static int __PropertyOffset_HoverMinPixel;

	internal static int __PropertyOffset_BottomTipsKeyTouch;

	internal static int __PropertyOffset_BottomTipsKeyKeyBoard;

	internal static int __PropertyOffset_BottomTipsKeyGamepad;

	internal static int __PropertyOffset_MainControlPullRodOpenMontage;

	internal static int __PropertyOffset_MainControlPullRodCloseMontage;

	internal static int __PropertyOffset_HelpId;

	internal static int __PropertyOffset_PlayTipsBubbleText;

	internal static int __PropertyOffset_MaxRollbackCount;

	internal static int __PropertyOffset_MovableFloorMoveSpeed;

	internal static int __PropertyOffset_GearMoveDurationMs;

	internal static int __PropertyOffset_ArrowNoHitWaitMs;

	internal static int __PropertyOffset_CharacterMoveSpeed;

	internal static int __PropertyOffset_MontagePlayRate;

	internal static int __PropertyOffset_AlertMontage;

	internal static int __PropertyOffset_BeHitFallMontage;

	internal static int __PropertyOffset_SpikeFallHeight;

	internal static int __PropertyOffset_IdleMontage;

	internal static int __PropertyOffset_BowDelayMs;

	internal static int __PropertyOffset_BowFlySpeed;

	internal static int __PropertyOffset_AudioEvents;

	private TArray<string>? _AudioEvents;

	internal static int __PropertyOffset_BowHitFx;

	internal static int __PropertyOffset_SpikeFallMontage;

	internal static int __PropertyOffset_BeforeAttackMoveDistance;

	internal static int __PropertyOffset_MoveFloorFx;

	internal static int __PropertyOffset_PetrifyEffect;

	internal static int __PropertyOffset_PetrifyDissolveEffect_0;

	internal static int __PropertyOffset_PetrifyDissolveEffect_1;

	internal static int __PropertyOffset_ConfirmBoxId;

	public TSoftClassPtr<TsBaseCharacter> MainControlClass
	{
		get
		{
			return new TSoftClassPtr<TsBaseCharacter>(((UnrealObject)this).NativePtr + __PropertyOffset_MainControlClass, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MainControlClass, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftClassPtr<TsBaseCharacter> StaticMonsterClass
	{
		get
		{
			return new TSoftClassPtr<TsBaseCharacter>(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMonsterClass, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMonsterClass, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftClassPtr<TsBaseCharacter> MoveMonsterClass
	{
		get
		{
			return new TSoftClassPtr<TsBaseCharacter>(((UnrealObject)this).NativePtr + __PropertyOffset_MoveMonsterClass, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MoveMonsterClass, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe int SingleGridSize
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SingleGridSize);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SingleGridSize) = value;
		}
	}

	public TSoftObjectPtr<UMaterialInstance> SingleLinkGridMaterial
	{
		get
		{
			return new TSoftObjectPtr<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_SingleLinkGridMaterial, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SingleLinkGridMaterial, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UMaterialInstance> RightAngleLinkGridMaterial
	{
		get
		{
			return new TSoftObjectPtr<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_RightAngleLinkGridMaterial, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_RightAngleLinkGridMaterial, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UMaterialInstance> StraightLinkGridMaterial
	{
		get
		{
			return new TSoftObjectPtr<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_StraightLinkGridMaterial, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_StraightLinkGridMaterial, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UMaterialInstance> ThreeLinkGridMaterial
	{
		get
		{
			return new TSoftObjectPtr<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_ThreeLinkGridMaterial, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ThreeLinkGridMaterial, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UMaterialInstance> AllLinkGridMaterial
	{
		get
		{
			return new TSoftObjectPtr<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_AllLinkGridMaterial, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_AllLinkGridMaterial, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public SWuWaGoRoleAnim StaticMonsterAnim
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _StaticMonsterAnim ?? (_StaticMonsterAnim = new SWuWaGoRoleAnim(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMonsterAnim, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SWuWaGoRoleAnim.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_StaticMonsterAnim, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TSoftClassPtr<UKuroAnimInstanceMonster> MoveMonsterAnimationBlueprint
	{
		get
		{
			return new TSoftClassPtr<UKuroAnimInstanceMonster>(((UnrealObject)this).NativePtr + __PropertyOffset_MoveMonsterAnimationBlueprint, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MoveMonsterAnimationBlueprint, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public SWuWaGoRoleAnim MoveMonsterAnim
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MoveMonsterAnim ?? (_MoveMonsterAnim = new SWuWaGoRoleAnim(((UnrealObject)this).NativePtr + __PropertyOffset_MoveMonsterAnim, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SWuWaGoRoleAnim.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_MoveMonsterAnim, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TSoftClassPtr<UKuroAnimInstanceMonster> MainControlAnimationBlueprint
	{
		get
		{
			return new TSoftClassPtr<UKuroAnimInstanceMonster>(((UnrealObject)this).NativePtr + __PropertyOffset_MainControlAnimationBlueprint, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MainControlAnimationBlueprint, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public SWuWaGoRoleAnim MainControlAnim
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MainControlAnim ?? (_MainControlAnim = new SWuWaGoRoleAnim(((UnrealObject)this).NativePtr + __PropertyOffset_MainControlAnim, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SWuWaGoRoleAnim.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_MainControlAnim, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> GridHoverRedArrowEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_GridHoverRedArrowEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_GridHoverRedArrowEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> GridHoverEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_GridHoverEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_GridHoverEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> StartPositionGridEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_StartPositionGridEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_StartPositionGridEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> EndPositionGridEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_EndPositionGridEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_EndPositionGridEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UMaterialInstance> CanMoveGridTipsMaterial1
	{
		get
		{
			return new TSoftObjectPtr<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_CanMoveGridTipsMaterial1, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CanMoveGridTipsMaterial1, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UMaterialInstance> CanMoveGridTipsMaterial2
	{
		get
		{
			return new TSoftObjectPtr<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_CanMoveGridTipsMaterial2, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CanMoveGridTipsMaterial2, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UMaterialInstance> CanMoveGridTipsMaterial3
	{
		get
		{
			return new TSoftObjectPtr<UMaterialInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_CanMoveGridTipsMaterial3, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CanMoveGridTipsMaterial3, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> StaticMonsterAttackRangeEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMonsterAttackRangeEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMonsterAttackRangeEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> MoveMonsterAttackRangeEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_MoveMonsterAttackRangeEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MoveMonsterAttackRangeEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe int TipButtonShowDeadCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipButtonShowDeadCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TipButtonShowDeadCount) = value;
		}
	}

	public unsafe int SwipeMinPixelDistance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SwipeMinPixelDistance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SwipeMinPixelDistance) = value;
		}
	}

	public unsafe int HoverMinPixel
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HoverMinPixel);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HoverMinPixel) = value;
		}
	}

	public unsafe string BottomTipsKeyTouch
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BottomTipsKeyTouch));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BottomTipsKeyTouch), value);
		}
	}

	public unsafe string BottomTipsKeyKeyBoard
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BottomTipsKeyKeyBoard));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BottomTipsKeyKeyBoard), value);
		}
	}

	public unsafe string BottomTipsKeyGamepad
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BottomTipsKeyGamepad));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BottomTipsKeyGamepad), value);
		}
	}

	public TSoftObjectPtr<UAnimMontage> MainControlPullRodOpenMontage
	{
		get
		{
			return new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_MainControlPullRodOpenMontage, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MainControlPullRodOpenMontage, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UAnimMontage> MainControlPullRodCloseMontage
	{
		get
		{
			return new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_MainControlPullRodCloseMontage, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MainControlPullRodCloseMontage, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe int HelpId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HelpId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HelpId) = value;
		}
	}

	public unsafe string PlayTipsBubbleText
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayTipsBubbleText));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayTipsBubbleText), value);
		}
	}

	public unsafe int MaxRollbackCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxRollbackCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxRollbackCount) = value;
		}
	}

	public unsafe int MovableFloorMoveSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MovableFloorMoveSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MovableFloorMoveSpeed) = value;
		}
	}

	public unsafe int GearMoveDurationMs
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_GearMoveDurationMs);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_GearMoveDurationMs) = value;
		}
	}

	public unsafe int ArrowNoHitWaitMs
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArrowNoHitWaitMs);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArrowNoHitWaitMs) = value;
		}
	}

	public unsafe int CharacterMoveSpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterMoveSpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CharacterMoveSpeed) = value;
		}
	}

	public unsafe float MontagePlayRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontagePlayRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontagePlayRate) = value;
		}
	}

	public TSoftObjectPtr<UAnimMontage> AlertMontage
	{
		get
		{
			return new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_AlertMontage, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_AlertMontage, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UAnimMontage> BeHitFallMontage
	{
		get
		{
			return new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_BeHitFallMontage, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BeHitFallMontage, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe int SpikeFallHeight
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpikeFallHeight);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpikeFallHeight) = value;
		}
	}

	public TSoftObjectPtr<UAnimMontage> IdleMontage
	{
		get
		{
			return new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_IdleMontage, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_IdleMontage, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe int BowDelayMs
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BowDelayMs);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BowDelayMs) = value;
		}
	}

	public unsafe int BowFlySpeed
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BowFlySpeed);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BowFlySpeed) = value;
		}
	}

	public TArray<string> AudioEvents
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AudioEvents ?? (_AudioEvents = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_AudioEvents, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(AudioEvents, value);
		}
	}

	public TSoftObjectPtr<UPrimaryDataAsset> BowHitFx
	{
		get
		{
			return new TSoftObjectPtr<UPrimaryDataAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_BowHitFx, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_BowHitFx, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UAnimMontage> SpikeFallMontage
	{
		get
		{
			return new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_SpikeFallMontage, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_SpikeFallMontage, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe float BeforeAttackMoveDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeforeAttackMoveDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeforeAttackMoveDistance) = value;
		}
	}

	public TSoftObjectPtr<UPrimaryDataAsset> MoveFloorFx
	{
		get
		{
			return new TSoftObjectPtr<UPrimaryDataAsset>(((UnrealObject)this).NativePtr + __PropertyOffset_MoveFloorFx, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MoveFloorFx, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe PD_CharacterControllerData_C? PetrifyEffect
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PetrifyEffect));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PetrifyEffect), (IUnrealUObject)(object)value);
		}
	}

	public unsafe PD_CharacterControllerData_C? PetrifyDissolveEffect_0
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PetrifyDissolveEffect_0));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PetrifyDissolveEffect_0), (IUnrealUObject)(object)value);
		}
	}

	public unsafe PD_CharacterControllerData_C? PetrifyDissolveEffect_1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<PD_CharacterControllerData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PetrifyDissolveEffect_1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PetrifyDissolveEffect_1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int ConfirmBoxId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfirmBoxId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfirmBoxId) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Gameplay/WuWaGo/BP_WuWaGo.BP_WuWaGo_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_WuWaGo_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_WuWaGo_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_WuWaGo_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
