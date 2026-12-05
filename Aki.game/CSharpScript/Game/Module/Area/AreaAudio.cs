using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Audio;
using UnrealEngine;

namespace CSharpScript.Game.Module.Area;

public class AreaAudio
{
	private readonly HashSet<int> MyTeamEntity = new HashSet<int>();

	public void Init()
	{
		AddEventListener();
	}

	public void Destroy()
	{
		GameAudioController.Instance.OnExitBattleState();
		RemoveEventListener();
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoadCompleted);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoadCompleted);
	}

	private void OnFormationLoadCompleted()
	{
		RefreshEvents();
	}

	private void RefreshEvents()
	{
		UnBindEvents();
		MyTeamEntity.Clear();
		BindEvents();
	}

	private void BindEvents()
	{
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true))
		{
			MyTeamEntity.Add(teamEntity.Id);
			EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, teamEntity, EEventName.RemoveEntity, OnRemoveEntity);
			EventSystem.Instance.AddWithTarget((object)teamEntity.Entity, EEventName.CharDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnCharHurtOthers));
		}
	}

	private void UnBindEvents()
	{
		if (MyTeamEntity.Count <= 0)
		{
			return;
		}
		foreach (int item in MyTeamEntity)
		{
			EntityHandle handle = CharacterModel.Instance.GetHandle(item);
			if (handle != null && handle.Valid)
			{
				EventSystem.Instance.RemoveWithTarget((object)handle.Entity, EEventName.CharDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnCharHurtOthers));
				EventSystem.Instance.RemoveWithTargetUseKey((object)this, (object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
			}
		}
		MyTeamEntity.Clear();
	}

	public void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (MyTeamEntity.Contains(handle.Id))
		{
			MyTeamEntity.Remove(handle.Id);
			EventSystem.Instance.RemoveWithTargetUseKey((object)this, (object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
			EventSystem.Instance.RemoveWithTarget((object)handle.Entity, EEventName.CharDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnCharHurtOthers));
		}
	}

	private bool CheckEntity(int entityId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null || Global.BaseCharacter == null)
		{
			return false;
		}
		CreatureDataComponent creatureDataComponent = val.GetComponent<CharacterActorComponent>()?.CreatureData;
		TsBaseCharacter tsBaseCharacter = val.GetComponent<CharacterActorComponent>()?.Actor;
		if (tsBaseCharacter == null)
		{
			return false;
		}
		if (CampUtils.GetCampRelationship(tsBaseCharacter.Camp, Global.BaseCharacter.Camp) != ERelation.Enemy)
		{
			return false;
		}
		BaseInfoComponent? obj = creatureDataComponent?.GetBaseInfo();
		if (obj == null || (int)obj.Category.MainType.GetValueOrDefault() != 4)
		{
			return false;
		}
		return true;
	}

	private void OnCharHurtOthers(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble damagePosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Damage damageData = damageResult.DamageData;
		if (damageData.CalculateType == 0 && CheckEntity(((ObjectBase)victim).Id) && GameAudioController.Instance.IsPlayingBattleMusic)
		{
			GameAudioController.Instance.TrySetPlayerHurtEnemy();
		}
	}
}
