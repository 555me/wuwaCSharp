using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.SkillButtonUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoBattleData : ISkillButtonUiEventInterface
{
	private const int DODGE_SKILL_ID = 700105;

	public BehaviorTreeUpdateDelegateProxy BehaviorDelegate = new BehaviorTreeUpdateDelegateProxy();

	private readonly Dictionary<string, KurotatoBattleSkillData> BattleSkillData = new Dictionary<string, KurotatoBattleSkillData>();

	private TimerHandle? NextTickTimerId;

	private readonly HashSet<KurotatoBattleSkillData> SkillCdChanged = new HashSet<KurotatoBattleSkillData>();

	public static KurotatoBattleData Create()
	{
		return new KurotatoBattleData();
	}

	public void InitBattleSkillData()
	{
		KurotatoBattleSkillData kurotatoBattleSkillData = new KurotatoBattleSkillData(700105);
		kurotatoBattleSkillData.InitData("闪避");
		BattleSkillData["闪避"] = kurotatoBattleSkillData;
	}

	public KurotatoBattleSkillData? GetBattleSkillData(string actionName)
	{
		return BattleSkillData.GetValueOrDefault(actionName);
	}

	public void Clear()
	{
		BehaviorDelegate.Clear();
		BattleSkillData.Clear();
		if (NextTickTimerId != null)
		{
			TimerSystem.Instance.Remove(NextTickTimerId);
			NextTickTimerId = null;
		}
		SkillCdChanged.Clear();
	}

	public void SkillCountChanged(GroupSkillCdInfo groupSkillCdInfo)
	{
		RefreshSkillCdNextTick(groupSkillCdInfo);
	}

	public void SkillRemainCdChanged(GroupSkillCdInfo groupSkillCdInfo)
	{
		RefreshSkillCdNextTick(groupSkillCdInfo);
	}

	private void RefreshSkillCdNextTick(GroupSkillCdInfo groupSkillCdInfo)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		foreach (int key in groupSkillCdInfo.SkillCdInfoMap.Keys)
		{
			foreach (KurotatoBattleSkillData value in BattleSkillData.Values)
			{
				if (value.GetSkillId() == key)
				{
					SkillCdChanged.Add(value);
				}
			}
		}
		if (NextTickTimerId == null)
		{
			NextTickTimerId = TimerSystem.Instance.Next((TTimerAction)NextTick, (Stat)null, (string)null);
		}
	}

	private void NextTick(float delta)
	{
		NextTickTimerId = null;
		foreach (KurotatoBattleSkillData item in SkillCdChanged)
		{
			item.RefreshSkillCd();
			EventSystem.Instance.Emit(EEventName.OnSkillButtonCdRefresh, item.GetButtonType());
		}
		SkillCdChanged.Clear();
	}

	public void SetBehaviorTreeVar(IDictionary<string, string> variableKeyNames)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> variableKeyName in variableKeyNames)
		{
			dictionary[variableKeyName.Key] = variableKeyName.Value;
		}
		BehaviorDelegate.SetBehaviorTreeVarRelation(dictionary);
	}

	public VarDefinePb? GetBehaviorTreeVar(EKurotatoSystemVarType varType)
	{
		return BehaviorDelegate.GetBehaviorTreeVar(varType.ToEnumString());
	}

	public int GetBehaviorTreeVarToNumber(EKurotatoSystemVarType varType)
	{
		return (int)BehaviorDelegate.GetBehaviorTreeVarToNumber(varType.ToEnumString());
	}

	public int GetCurrencyCount()
	{
		return GetBehaviorTreeVarToNumber(EKurotatoSystemVarType.Gold);
	}

	public int GetRoleLevel()
	{
		return GetBehaviorTreeVarToNumber(EKurotatoSystemVarType.RoleLevel);
	}

	public int GetRoleExp()
	{
		return GetBehaviorTreeVarToNumber(EKurotatoSystemVarType.TotalRoleExp);
	}

	public int GetBatchConfigId()
	{
		return GetBehaviorTreeVarToNumber(EKurotatoSystemVarType.BatchConfigId);
	}

	public int GetBatch()
	{
		return GetBehaviorTreeVarToNumber(EKurotatoSystemVarType.Batch);
	}

	public EKurotatoBatchType GetBatchType()
	{
		return (EKurotatoBatchType)GetBehaviorTreeVarToNumber(EKurotatoSystemVarType.BatchType);
	}

	public int GetMaxBatch()
	{
		return GetBehaviorTreeVarToNumber(EKurotatoSystemVarType.MaxBatch);
	}

	public int GetChestCount()
	{
		return GetBehaviorTreeVarToNumber(EKurotatoSystemVarType.TreasureBoxCount);
	}

	public int GetUpgradeCount()
	{
		return GetBehaviorTreeVarToNumber(EKurotatoSystemVarType.UpgradeCount);
	}

	public int GetComboKillCount()
	{
		return GetBehaviorTreeVarToNumber(EKurotatoSystemVarType.ConsecutiveKillCount);
	}

	public int GetGoldGainEfficiency()
	{
		return GetBehaviorTreeVarToNumber(EKurotatoSystemVarType.GoldGainEfficiency);
	}

	public int GetSpareGold()
	{
		return GetBehaviorTreeVarToNumber(EKurotatoSystemVarType.SpareGold);
	}

	public int GetPlayerPropertyValue(int propId)
	{
		UKSC_AttrSet? playerAttrSet = GetPlayerAttrSet();
		int? num;
		if (playerAttrSet == null)
		{
			num = null;
		}
		else
		{
			TMap<EKSC_AttrType, int> attrs_ = playerAttrSet.Attrs_;
			num = ((attrs_ != null) ? DictionaryExtension.GetValueOrNull<EKSC_AttrType, int>((IReadOnlyDictionary<EKSC_AttrType, int>)attrs_, (EKSC_AttrType)(byte)propId) : ((int?)null));
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}

	public UKSC_AttrSet? GetPlayerAttrSet()
	{
		KscSubModelBase? curSubModel = KuroSimpleCombatController.Instance.CurSubModel;
		if (curSubModel == null)
		{
			return null;
		}
		AKSC_Entity kscPlayerEntity = curSubModel.KscPlayerEntity;
		if (kscPlayerEntity == null)
		{
			return null;
		}
		UKSC_SkillComp skillComp = kscPlayerEntity.GetSkillComp();
		if (skillComp == null)
		{
			return null;
		}
		return skillComp.AttrSet_;
	}

	public bool IsPlayerPropertyLocked(int propId)
	{
		UKSC_AttrSet? playerAttrSet = GetPlayerAttrSet();
		if (playerAttrSet == null)
		{
			return false;
		}
		return playerAttrSet.IsAttrValueLocked((EKSC_AttrType)(byte)propId);
	}

	public int GetPlayerPropertyLockedValue(int propId)
	{
		UKSC_AttrSet playerAttrSet = GetPlayerAttrSet();
		if (playerAttrSet == null)
		{
			return 0;
		}
		int result = 0;
		playerAttrSet.GetLockedAttrValue((EKSC_AttrType)(byte)propId, ref result);
		return result;
	}

	public bool AssignAllPlayerAttrListen(FOnKSCAllAttrChange delegateFunc)
	{
		UKSC_AttrSet playerAttrSet = GetPlayerAttrSet();
		if (playerAttrSet == null)
		{
			return false;
		}
		playerAttrSet.AssignAllAttrListen(ref delegateFunc);
		return true;
	}

	public void RemoveAllPlayerAttrListen(FOnKSCAllAttrChange delegateFunc)
	{
		UKSC_AttrSet? playerAttrSet = GetPlayerAttrSet();
		if (playerAttrSet != null)
		{
			playerAttrSet.RemoveAllAttrListen(ref delegateFunc);
		}
	}
}
