using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class KscSubModelBase
{
	public EKscGameplayType KscGameplayType;

	public readonly Dictionary<int, KSCBaseProperty> PropertyConfigs = new Dictionary<int, KSCBaseProperty>();

	public readonly Dictionary<int, (FKSCSkillTableRow, string)> SkillDataDt = new Dictionary<int, (FKSCSkillTableRow, string)>();

	public readonly Dictionary<int, (FKSCEntityTableRow, string)> EntityDataDt = new Dictionary<int, (FKSCEntityTableRow, string)>();

	private readonly Dictionary<long, int> LogicProxy = new Dictionary<long, int>();

	public readonly UiAsyncTaskManager EntityProcessMgr = new UiAsyncTaskManager();

	public Dictionary<int, KscEntityHandle> KscEntities = new Dictionary<int, KscEntityHandle>();

	public Dictionary<int, FKSCDamage> DamageIds = new Dictionary<int, FKSCDamage>();

	public UKuroFastCollisionAlgorithm? KfcAlgorithm;

	public AKSC_Entity KscPlayerEntity;

	public long KscPlayerCreatureDataId;

	public int KscPlayerEntityId;

	public KscHeadStateData KscPlayerHeadStateData;

	public float NextPlayerHpSyncTime;

	public bool IsHpModify;

	public EKscInitState KscInitState;

	public EKscGameplayType GameplayType => KscGameplayType;

	public virtual string GetSkillDtPath()
	{
		return "";
	}

	public virtual string GetEntityDtPath()
	{
		return "";
	}

	public bool Init()
	{
		return OnInit();
	}

	public bool Clear()
	{
		PropertyConfigs.Clear();
		SkillDataDt.Clear();
		EntityDataDt.Clear();
		LogicProxy.Clear();
		KscEntities.Clear();
		DamageIds.Clear();
		SetKscPlayerEntity(null, 0L);
		KscInitState = EKscInitState.None;
		return OnClear();
	}

	protected virtual bool OnInit()
	{
		return true;
	}

	protected virtual bool OnClear()
	{
		return true;
	}

	public void SetLogicProxy(long creatureId, int kscEntityId)
	{
		LogicProxy[creatureId] = kscEntityId;
	}

	public int? GetLogicProxy(long creatureId)
	{
		if (LogicProxy == null || LogicProxy.Count == 0)
		{
			return null;
		}
		if (!LogicProxy.TryGetValue(creatureId, out var value))
		{
			return null;
		}
		return value;
	}

	public KscEntityHandle GetKscEntityHandle(long creatureId)
	{
		int? logicProxy = GetLogicProxy(creatureId);
		if (!logicProxy.HasValue)
		{
			return null;
		}
		if (!KscEntities.TryGetValue(logicProxy.Value, out KscEntityHandle value))
		{
			return null;
		}
		return value;
	}

	public bool RemoveLogicProxy(long creatureId)
	{
		return LogicProxy.Remove(creatureId);
	}

	public List<long> GetAllEntityIds()
	{
		return new List<long>(LogicProxy.Keys);
	}

	public long GetEntityCreatureId(int kscEntityId)
	{
		if (KscEntities.TryGetValue(kscEntityId, out KscEntityHandle value) && value != null && value.Valid)
		{
			return value.CreatureDataId;
		}
		return 0L;
	}

	public string GetEntityPathById(int id)
	{
		if (EntityDataDt.TryGetValue(id, out (FKSCEntityTableRow, string) value))
		{
			return value.Item2;
		}
		return null;
	}

	public void SetKscPlayerEntity(AKSC_Entity kscPlayerEntity, long creatureDataId)
	{
		KscPlayerEntity = kscPlayerEntity;
		NextPlayerHpSyncTime = 0f;
		IsHpModify = false;
		if (kscPlayerEntity == null)
		{
			KscPlayerEntityId = 0;
			KscPlayerCreatureDataId = 0L;
			KscPlayerHeadStateData = null;
			EventSystem.Instance.Emit(EEventName.OnKscPlayerHpChanged);
			return;
		}
		KscPlayerEntityId = kscPlayerEntity.EntityId_;
		KscPlayerCreatureDataId = creatureDataId;
		KscPlayerHeadStateData = new KscHeadStateData();
		KscPlayerHeadStateData.EntityId = KscPlayerEntityId;
		UKSC_SkillComp skillComp = kscPlayerEntity.GetSkillComp();
		object obj;
		if (skillComp == null)
		{
			obj = null;
		}
		else
		{
			UKSC_AttrSet attrSet_ = skillComp.AttrSet_;
			obj = ((attrSet_ != null) ? attrSet_.Attrs_ : null);
		}
		TMap<EKSC_AttrType, int> val = (TMap<EKSC_AttrType, int>)obj;
		if (val != null)
		{
			KscPlayerHeadStateData.MaxHp = ((IReadOnlyDictionary<EKSC_AttrType, int>)val).GetValueOrDefault((EKSC_AttrType)2, 0);
			KscPlayerHeadStateData.Hp = ((IReadOnlyDictionary<EKSC_AttrType, int>)val).GetValueOrDefault((EKSC_AttrType)3, 0);
			KscPlayerHeadStateData.Shield = ((IReadOnlyDictionary<EKSC_AttrType, int>)val).GetValueOrDefault((EKSC_AttrType)4, 0);
		}
		else
		{
			KscPlayerHeadStateData.MaxHp = 0;
			KscPlayerHeadStateData.Hp = 0;
			KscPlayerHeadStateData.Shield = 0;
		}
		EventSystem.Instance.Emit(EEventName.OnKscPlayerHpChanged);
	}

	public bool IsMapLoadOrWorldDone()
	{
		if (KscInitState != EKscInitState.MapLoad)
		{
			return KscInitState == EKscInitState.WorldDone;
		}
		return true;
	}

	public virtual bool IsCreatureIdValid(int creatureId)
	{
		return false;
	}
}
