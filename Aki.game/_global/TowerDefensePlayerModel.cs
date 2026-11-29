using System;
using System.Collections.Generic;
using CSharpScript.Game.KuroSimpleCombat;
using UnrealEngine;

public class TowerDefensePlayerModel
{
	public static readonly int PlayerEntityKey;

	public static readonly int FollowerEntityKey;

	public bool TowerDefenseWorldDone;

	public bool HasInitKSCEntity;

	public EntityHandle? PendingRoleHandle;

	public KscEntityHandle? PossessedPlayerHandle;

	public long? PendingFollowerCreatureId;

	public int[]? PendingFollowers;

	public KscEntityHandle? PossessedFollowerHandle;

	public Dictionary<int, TowerDefenseFollowerProxy>? PossessedFollowerProxies;

	public int? CurrentFollowerProxyId;

	public bool CurrentFollowerEnable;

	public Dictionary<int, TDPlayerDefine.ISkill>? AllSkillId2SkillData;

	public Dictionary<EKSC_OperateType, List<TDPlayerDefine.ISkill>>? BindFollowerSkills;

	public Dictionary<int, TDPlayerDefine.ISkill>? SkillId2SkillData;

	public TDPlayerDefine.ISkill? ChargeSkill;

	public bool LastSkillChargeFull;

	public int ChargeCueHandle;

	public List<int>? FollowCueHandle;

	public List<int>? FollowerCdCueHandle;

	public TDPlayerDefine.EFollowerState FollowerState;

	public string? PsFeedbackId;

	public bool IsInAutoCast;

	public bool IsInCharge;

	public bool IsInFollowerInit;

	public AKSC_Entity_AssistMachine? PossessedFollowerKscEntity
	{
		get
		{
			KscEntityHandle? possessedFollowerHandle = PossessedFollowerHandle;
			if (possessedFollowerHandle == null || !possessedFollowerHandle.Valid)
			{
				UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
				(string, object) reference = ("possessed player", PossessedPlayerHandle?.KscEntity);
				KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)kscWorld, "塔防跟随物异常", new ReadOnlySpan<(string, object)>(in reference));
				return null;
			}
			AKSC_Entity? kscEntity = PossessedFollowerHandle.KscEntity;
			AKSC_Entity_AssistMachine val = (AKSC_Entity_AssistMachine)(object)((kscEntity is AKSC_Entity_AssistMachine) ? kscEntity : null);
			if (val == null)
			{
				KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防跟随物类型异常", ("possessed follower", (object)val));
				return null;
			}
			return val;
		}
	}

	public Entity? PossessedFollowerEntity
	{
		get
		{
			long? num = PossessedFollowerHandle?.CreatureDataId;
			if (!num.HasValue || num.Value == 0L)
			{
				KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防跟随物实体异常", ("creature Id", (object)num));
				return null;
			}
			EntityHandle entity = CreatureModel.Instance.GetEntity(num.Value);
			if (entity == null)
			{
				KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防跟随物实体异常", ("creature Id", (object)num));
				return null;
			}
			return (Entity?)(object)entity.Entity;
		}
	}

	public bool PossessedFollowerEnabled
	{
		get
		{
			Entity possessedFollowerEntity = PossessedFollowerEntity;
			if (possessedFollowerEntity == null)
			{
				return false;
			}
			return !possessedFollowerEntity.HasDisableKey((EEntityDisableKey)2);
		}
	}

	public AActor? PossessedFollowerActor
	{
		get
		{
			Entity? possessedFollowerEntity = PossessedFollowerEntity;
			return (AActor?)(object)((possessedFollowerEntity != null) ? possessedFollowerEntity.GetComponent<CharacterActorComponent>() : null)?.Actor;
		}
	}

	static TowerDefensePlayerModel()
	{
		PlayerEntityKey = 1001;
		FollowerEntityKey = 1002;
	}

	public bool OnStop()
	{
		PendingRoleHandle = null;
		PossessedPlayerHandle = null;
		PendingFollowerCreatureId = null;
		PendingFollowers = null;
		PossessedFollowerHandle = null;
		PossessedFollowerProxies = null;
		CurrentFollowerProxyId = null;
		CurrentFollowerEnable = false;
		BindFollowerSkills = null;
		SkillId2SkillData = null;
		ChargeSkill = null;
		LastSkillChargeFull = false;
		ChargeCueHandle = 0;
		FollowCueHandle = null;
		IsInAutoCast = false;
		IsInCharge = false;
		FollowerCdCueHandle = null;
		FollowerState = TDPlayerDefine.EFollowerState.None;
		PsFeedbackId = null;
		TowerDefenseWorldDone = false;
		HasInitKSCEntity = false;
		AllSkillId2SkillData = null;
		IsInFollowerInit = false;
		return true;
	}
}
