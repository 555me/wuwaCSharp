using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.SkillButtonUi;

public class SurvivorsRogueBattleData : ISkillButtonUiEventInterface
{
	private const int ACTIVE_SKILL_ID = 220003;

	private const int DODGE_SKILL_ID = 100001;

	public BehaviorTreeUpdateDelegateProxy BehaviorDelegate = new BehaviorTreeUpdateDelegateProxy();

	private readonly Dictionary<string, SurvivorsRogueBattleSkillData> BattleSkillData = new Dictionary<string, SurvivorsRogueBattleSkillData>();

	public bool EndlessWaveEnabled => GetBehaviorTreeVarToNumber((ESurvivorsRougeSystemVarType)3) == 1;

	public static SurvivorsRogueBattleData Create()
	{
		return new SurvivorsRogueBattleData();
	}

	public void InitBattleSkillData()
	{
		BattleSkillData["技能1"] = CreateSkillData(220003, "技能1");
		BattleSkillData["闪避"] = CreateSkillData(100001, "闪避");
	}

	private SurvivorsRogueBattleSkillData CreateSkillData(int skillId, string actionName)
	{
		SurvivorsRogueBattleSkillData survivorsRogueBattleSkillData = new SurvivorsRogueBattleSkillData(skillId);
		survivorsRogueBattleSkillData.InitData(actionName);
		return survivorsRogueBattleSkillData;
	}

	public SurvivorsRogueBattleSkillData? GetBattleSkillData(string actionName)
	{
		if (!BattleSkillData.TryGetValue(actionName, out SurvivorsRogueBattleSkillData value))
		{
			return null;
		}
		return value;
	}

	public void Clear()
	{
		BehaviorDelegate?.Clear();
		BattleSkillData.Clear();
	}

	public bool IsCoinEfficiencyEnhance()
	{
		return true;
	}

	public void SetBehaviorTreeVar(Dictionary<string, string> variableKeyNames)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> variableKeyName in variableKeyNames)
		{
			dictionary[variableKeyName.Key] = variableKeyName.Value;
		}
		BehaviorDelegate.SetBehaviorTreeVarRelation(dictionary);
	}

	public VarDefinePb? GetBehaviorTreeVar(ESurvivorsRougeSystemVarType varType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return BehaviorDelegate.GetBehaviorTreeVar(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString(varType));
	}

	public int GetBehaviorTreeVarToNumber(ESurvivorsRougeSystemVarType varType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return (int)BehaviorDelegate.GetBehaviorTreeVarToNumber(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString(varType));
	}

	public int GetCurrencyCount()
	{
		return GetBehaviorTreeVarToNumber((ESurvivorsRougeSystemVarType)0);
	}

	public int GetBatch()
	{
		return GetBehaviorTreeVarToNumber((ESurvivorsRougeSystemVarType)1);
	}

	public int GetMaxBatch()
	{
		return GetBehaviorTreeVarToNumber((ESurvivorsRougeSystemVarType)2);
	}

	public int GetChestCount()
	{
		return GetBehaviorTreeVarToNumber((ESurvivorsRougeSystemVarType)4);
	}

	public int GetComboKillCount()
	{
		return GetBehaviorTreeVarToNumber((ESurvivorsRougeSystemVarType)5);
	}

	public int GetGoldGainEfficiency()
	{
		return GetBehaviorTreeVarToNumber((ESurvivorsRougeSystemVarType)6);
	}

	public void EquipExplorePhantomSkill()
	{
	}

	public void SkillCountChanged(GroupSkillCdInfo groupSkillCdInfo)
	{
		RefreshSkillCd(groupSkillCdInfo);
	}

	public void SkillRemainCdChanged(GroupSkillCdInfo groupSkillCdInfo)
	{
		RefreshSkillCd(groupSkillCdInfo);
	}

	private void RefreshSkillCd(GroupSkillCdInfo groupSkillCdInfo)
	{
		foreach (int key in groupSkillCdInfo.SkillCdInfoMap.Keys)
		{
			foreach (SurvivorsRogueBattleSkillData value in BattleSkillData.Values)
			{
				if (value.GetSkillId() == key)
				{
					value.RefreshSkillCd();
					EventSystem.Instance.Emit(EEventName.OnSkillButtonCdRefresh, value.GetButtonType());
				}
			}
		}
	}
}
