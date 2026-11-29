using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Core.Fight;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class CharacterWeapon
{
	public Nullable NormalSocket;

	public Nullable BattleSocket;

	public int? BattleEffectId;

	public FTransformDouble LerpStartTransform;

	public FTransformDouble LerpEndTransform;

	public bool WeaponHidden;

	public int WeaponHideEffect;

	public HashSet<int> WeaponBuffEffects = new HashSet<int>();

	public int SceneInteractId;

	public int SceneInteractWeaponType;

	public WeaponMeshVisibleHelper VisibleHelper;

	public int Index;

	public UMeshComponent Mesh;

	public UEffectModelBase? HideEffectMode;

	public int? EntityId;

	public CharacterWeapon(int index, UMeshComponent mesh, UEffectModelBase? hideEffectMode, int? entityId = null)
	{
		Index = index;
		Mesh = mesh;
		HideEffectMode = hideEffectMode;
		EntityId = entityId;
		VisibleHelper = new WeaponMeshVisibleHelper(this);
	}

	public void Destroy()
	{
		ReleaseHideEffect();
		if (SceneInteractId != 0)
		{
			SceneBattleInteractModel.Instance.DestroySceneBattleInteract(SceneInteractId);
		}
	}

	public void ReleaseHideEffect()
	{
		if (EffectSystem.Instance.IsValid(WeaponHideEffect))
		{
			EffectSystem.Instance.StopEffectById(WeaponHideEffect, "[CharacterWeapon.Destroy]", immediately: true);
			WeaponHideEffect = 0;
		}
	}

	public void ShowHideEffect(string? effectPath = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		FTransformDouble transform = ((USceneComponent)Mesh).D_GetSocketTransform(FNameUtil.EMPTY, (ERelativeTransformSpace)0);
		if (!EffectSystem.Instance.IsValid(WeaponHideEffect))
		{
			SkeletalMeshEffectContext skeletalMeshEffectContext = new SkeletalMeshEffectContext(EntityId);
			skeletalMeshEffectContext.SkeletalMeshComp = (USkeletalMeshComponent)Mesh;
			WeaponHideEffect = EffectSystem.Instance.SpawnEffect((UObject?)(object)Mesh, new Nullable(transform), effectPath ?? "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_WeaponEnd.DA_Fx_Group_WeaponEnd", "[CharacterWeapon.ShowHideEffect]", skeletalMeshEffectContext);
		}
		if (!EffectSystem.Instance.IsValid(WeaponHideEffect))
		{
			WeaponHideEffect = 0;
			return;
		}
		UpdateHideEffectStateInSelfCentered();
		if (string.IsNullOrEmpty(effectPath))
		{
			OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(WeaponHideEffect);
			effectActor.K2_AttachToComponent((USceneComponent?)(object)Mesh, FNameUtil.EMPTY, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
			FHitResult sweepHitResult = new FHitResult();
			effectActor.D_K2_SetActorTransform(in transform, bSweep: false, ref sweepHitResult, bTeleport: true);
		}
	}

	public void SetBuffEffectsHiddenInGame(bool isHidden)
	{
		List<int> list = null;
		foreach (int weaponBuffEffect in WeaponBuffEffects)
		{
			if (!EffectSystem.Instance.IsValid(weaponBuffEffect))
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(weaponBuffEffect);
			}
			else
			{
				AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(weaponBuffEffect);
				if (sureEffectActor != null && ((UnrealObject)sureEffectActor).IsValid() && sureEffectActor.bHidden != isHidden)
				{
					EffectSystem.Instance.SetEffectHidden(weaponBuffEffect, isHidden);
				}
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			WeaponBuffEffects.Remove(item);
		}
	}

	public void AddBuffEffect(int effectId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		WeaponBuffEffects.Add(effectId);
		if (WeaponHidden && EffectSystem.Instance.GetEffectActor(effectId).IsValid())
		{
			EffectSystem.Instance.SetEffectHidden(effectId, bHidden: true);
		}
	}

	public void RemoveBuffEffect(int effectId)
	{
		WeaponBuffEffects.Remove(effectId);
	}

	public void InitWeaponSceneInteract(int weaponType)
	{
		SceneInteractWeaponType = weaponType;
	}

	public void UpdateSceneInteractEnable(bool isWeaponOut)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (!SceneBattleInteractModel.Instance.Open)
		{
			SceneInteractId = 0;
			return;
		}
		bool flag = isWeaponOut && !WeaponHidden;
		if (SceneInteractId == 0)
		{
			if (!flag)
			{
				return;
			}
			BP_SceneBattleInteract_C weaponInteractConfig = SceneBattleInteractModel.Instance.GetWeaponInteractConfig(SceneInteractWeaponType);
			if (weaponInteractConfig != null)
			{
				SceneBattleInteractEffect sceneBattleInteractEffect = SceneBattleInteractModel.Instance.CreateSceneBattleInteract(weaponInteractConfig);
				if (sceneBattleInteractEffect != null)
				{
					SceneInteractId = sceneBattleInteractEffect.Id;
					sceneBattleInteractEffect.SetIsCommonWeapon(isCommonWeapon: true);
					sceneBattleInteractEffect.SetDispatchWeaponEventEnable(enable: true);
					sceneBattleInteractEffect.BindEntityId(EntityId.GetValueOrDefault());
					sceneBattleInteractEffect.SetUpdateLocationSocket(Mesh, FNameUtil.EMPTY);
					sceneBattleInteractEffect.SetEnable(enable: true);
				}
			}
		}
		else
		{
			SceneBattleInteractModel.Instance.SetSceneBattleInteractEnable(SceneInteractId, flag);
		}
	}

	public void UpdateSelfCenteredState()
	{
		UpdateHideEffectStateInSelfCentered();
	}

	public void UpdateHideEffectStateInSelfCentered()
	{
		if (!EntityId.HasValue || !EffectSystem.Instance.IsValid(WeaponHideEffect))
		{
			return;
		}
		PawnTimeScaleComponent component = EntitySystem.Instance.GetComponent<PawnTimeScaleComponent>(EntityId.Value);
		if (component != null && ((EntityComponent)component).Valid)
		{
			ForeverTimeScale topForeverTimeScaleConfig = component.GetTopForeverTimeScaleConfig(ESourceEffectGroup.LogicAndView);
			if (topForeverTimeScaleConfig != null)
			{
				EffectSystem.Instance.SetAdditionTimeScale(topForeverTimeScaleConfig.SourceType, WeaponHideEffect, topForeverTimeScaleConfig.TimeDilation);
			}
		}
	}
}
