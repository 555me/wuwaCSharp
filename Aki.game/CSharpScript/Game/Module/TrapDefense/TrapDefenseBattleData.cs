using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Module.TowerDefenseEvent;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBattleData : ISkillButtonUiEventInterface
{
	private readonly Dictionary<ETrapDefenseSystemVarType, string> BehaviorTreeVarMap = new Dictionary<ETrapDefenseSystemVarType, string>();

	private readonly Dictionary<ETrapDefenseSystemVarType, HashSet<TTreeVarUpdateDelegate>> TempTreeVarDelegateMap = new Dictionary<ETrapDefenseSystemVarType, HashSet<TTreeVarUpdateDelegate>>();

	private readonly Dictionary<TrapDefenseParamType, float> TechParamMap = new Dictionary<TrapDefenseParamType, float>();

	private readonly Dictionary<string, TrapDefenseBattleSkillData> BattleSkillData = new Dictionary<string, TrapDefenseBattleSkillData>();

	public bool IsShopOpen;

	public bool IsSpecialShow;

	public float PreviewCountDown;

	public int ComboNum;

	public bool HasStartAkEvent;

	public bool IsPurificationItemEnough => GetCurrentPurificationItemCount() >= GetPurificationItemConsume();

	public bool IsCanBuildMachine
	{
		get
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			Nullable currentBatchData = TrapDefenseModel.Instance.GetCurrentBatchData();
			if (!currentBatchData.HasValue)
			{
				return false;
			}
			bool flag = TowerDefenseEventController.Instance.IsInPreview();
			TrapDefenseWave value = currentBatchData.Value;
			return value.CanBuildMachine & flag;
		}
	}

	public static TrapDefenseBattleData Create()
	{
		TrapDefenseBattleData trapDefenseBattleData = new TrapDefenseBattleData();
		trapDefenseBattleData.Init();
		return trapDefenseBattleData;
	}

	private void Init()
	{
	}

	private void AddTempTreeVarDelegate(ETrapDefenseSystemVarType key, TTreeVarUpdateDelegate @delegate)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!TempTreeVarDelegateMap.TryGetValue(key, out HashSet<TTreeVarUpdateDelegate> value))
		{
			value = new HashSet<TTreeVarUpdateDelegate>();
			TempTreeVarDelegateMap[key] = value;
		}
		value.Add(@delegate);
	}

	private void RemoveTempTreeVarDelegate(ETrapDefenseSystemVarType key, TTreeVarUpdateDelegate @delegate)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (TempTreeVarDelegateMap.TryGetValue(key, out HashSet<TTreeVarUpdateDelegate> value))
		{
			value.Remove(@delegate);
		}
	}

	private void ClearTempTreeVarDelegate()
	{
		TempTreeVarDelegateMap.Clear();
	}

	public void Clear()
	{
		BehaviorTreeVarMap.Clear();
		TechParamMap.Clear();
		BattleSkillData.Clear();
		ClearTempTreeVarDelegate();
	}

	public void AddTreeVarUpdateDelegate(ETrapDefenseSystemVarType key, TTreeVarUpdateDelegate @delegate)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonInfo instanceDungeonInfo = InstanceDungeonModel.Instance.GetInstanceDungeonInfo();
		if (instanceDungeonInfo != null && instanceDungeonInfo.Tree != null)
		{
			if (BehaviorTreeVarMap.TryGetValue(key, out string value))
			{
				instanceDungeonInfo.Tree.AddTreeVarUpdateDelegate(value, @delegate);
			}
			else
			{
				AddTempTreeVarDelegate(key, @delegate);
			}
		}
	}

	public void RemoveTreeVarUpdateDelegate(ETrapDefenseSystemVarType key, TTreeVarUpdateDelegate @delegate)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonInfo instanceDungeonInfo = InstanceDungeonModel.Instance.GetInstanceDungeonInfo();
		if (instanceDungeonInfo != null && instanceDungeonInfo.Tree != null)
		{
			if (BehaviorTreeVarMap.TryGetValue(key, out string value))
			{
				instanceDungeonInfo.Tree.RemoveTreeVarUpdateDelegate(value, @delegate);
			}
			else
			{
				RemoveTempTreeVarDelegate(key, @delegate);
			}
		}
	}

	public void SetBehaviorTreeVar(Dictionary<string, string> variableKeyNames)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		BehaviorTreeVarMap.Clear();
		InstanceDungeonInfo instanceDungeonInfo = InstanceDungeonModel.Instance.GetInstanceDungeonInfo();
		foreach (var (value, text3) in variableKeyNames)
		{
			ETrapDefenseSystemVarType key = (ETrapDefenseSystemVarType)Enum.Parse(typeof(ETrapDefenseSystemVarType), value);
			BehaviorTreeVarMap[key] = text3;
			if (!TempTreeVarDelegateMap.TryGetValue(key, out HashSet<TTreeVarUpdateDelegate> value2) || instanceDungeonInfo == null || instanceDungeonInfo.Tree == null)
			{
				continue;
			}
			foreach (TTreeVarUpdateDelegate item in value2)
			{
				instanceDungeonInfo.Tree.AddTreeVarUpdateDelegate(text3, item);
				item(null, instanceDungeonInfo.Tree.GetTreeVarByKey(text3));
			}
			TempTreeVarDelegateMap.Remove(key);
		}
	}

	private VarDefinePb? GetBehaviorTreeVar(ETrapDefenseSystemVarType key)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!BehaviorTreeVarMap.TryGetValue(key, out string value))
		{
			return null;
		}
		return InstanceDungeonModel.Instance.GetInstanceDungeonInfo()?.Tree?.GetTreeVarByKey(value);
	}

	public long GetBehaviorTreeVarToNumber(ETrapDefenseSystemVarType key)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		VarDefinePb? behaviorTreeVar = GetBehaviorTreeVar(key);
		if (behaviorTreeVar == null)
		{
			return 0L;
		}
		return behaviorTreeVar.Int;
	}

	public long GetGoldNum()
	{
		return GetBehaviorTreeVarToNumber((ETrapDefenseSystemVarType)1);
	}

	public long GetHealth()
	{
		return GetBehaviorTreeVarToNumber((ETrapDefenseSystemVarType)0);
	}

	public int GetBatch()
	{
		return (int)GetBehaviorTreeVarToNumber((ETrapDefenseSystemVarType)3);
	}

	public long GetMaxBatch()
	{
		return GetBehaviorTreeVarToNumber((ETrapDefenseSystemVarType)2);
	}

	public long GetTrapCount()
	{
		return GetBehaviorTreeVarToNumber((ETrapDefenseSystemVarType)4);
	}

	public long GetMaxTrapCount()
	{
		return GetBehaviorTreeVarToNumber((ETrapDefenseSystemVarType)5);
	}

	public int GetCurrentPurificationItemCount()
	{
		return TrapDefenseModel.Instance.BattleInventoryData.GetItemData(1)?.InventoryCount ?? 0;
	}

	public int GetPurificationItemConsume()
	{
		return TowerDefenseEventController.Instance.RaycastResult.PollutedNum;
	}

	public void SetTechParamMapVar(Dictionary<int, int> techParamMap)
	{
		if (techParamMap == null)
		{
			return;
		}
		TechParamMap.Clear();
		foreach (var (num3, num4) in techParamMap)
		{
			TechParamMap[(TrapDefenseParamType)num3] = num4;
		}
	}

	public float GetSlotCount()
	{
		if (!TechParamMap.TryGetValue((TrapDefenseParamType)3, out var value))
		{
			return 0f;
		}
		return value;
	}

	public float GetAuxiliaryLimit()
	{
		if (!TechParamMap.TryGetValue((TrapDefenseParamType)2, out var value))
		{
			return 1f;
		}
		return value;
	}

	public void SetShopOpen(bool isOpen)
	{
		IsShopOpen = isOpen;
	}

	public void SetPreviewCountDown(float countDown)
	{
		PreviewCountDown = countDown;
	}

	public void SetComboNum(int num)
	{
		ComboNum = num;
		EventSystem.Instance.Emit(EEventName.TrapDefenseComboNumChange, num);
	}

	public void SetSpecialShow(bool isShow)
	{
		IsSpecialShow = isShow;
	}

	public TrapDefenseBattleSkillData GetSkillData(string actionName)
	{
		if (!BattleSkillData.TryGetValue(actionName, out TrapDefenseBattleSkillData value))
		{
			value = ((!(actionName == "塔防道具")) ? new TrapDefenseBattleSkillData() : new TrapDefenseBattleExploreSkillData());
			value.InitData(actionName);
			BattleSkillData[actionName] = value;
		}
		return value;
	}

	public void RefreshExploreSkillData()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int currentExploreSkillId = RouletteModel.Instance.CurrentExploreSkillId;
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(currentExploreSkillId);
		if (exploreConfigById.HasValue)
		{
			ExploreTools value = exploreConfigById.Value;
			if (value.SkillType == 5)
			{
				TrapDefenseBattleExploreSkillData trapDefenseBattleExploreSkillData = GetSkillData("塔防道具") as TrapDefenseBattleExploreSkillData;
				trapDefenseBattleExploreSkillData.SetExploreSkillId(currentExploreSkillId);
				bool flag = RouletteModel.Instance.IsExploreRouletteOpen();
				bool curInstToLevelDataHasShop = TrapDefenseModel.Instance.GetCurInstToLevelDataHasShop();
				trapDefenseBattleExploreSkillData.SetVisible(flag & curInstToLevelDataHasShop);
				EventSystem.Instance.Emit(EEventName.OnSkillButtonSkillIdRefresh, trapDefenseBattleExploreSkillData.GetButtonType());
			}
		}
	}

	private void RefreshSkillCd(GroupSkillCdInfo groupSkillCdInfo)
	{
		foreach (int key in groupSkillCdInfo.SkillCdInfoMap.Keys)
		{
			foreach (TrapDefenseBattleSkillData value in BattleSkillData.Values)
			{
				if (value.GetSkillId() == key)
				{
					value.RefreshSkillCd();
					EventSystem.Instance.Emit(EEventName.OnSkillButtonCdRefresh, value.GetButtonType());
				}
			}
		}
	}

	public void EquipExplorePhantomSkill()
	{
		RefreshExploreSkillData();
	}

	public void SkillCountChanged(GroupSkillCdInfo groupSkillCdInfo)
	{
		RefreshSkillCd(groupSkillCdInfo);
	}

	public void SkillRemainCdChanged(GroupSkillCdInfo groupSkillCdInfo)
	{
		RefreshSkillCd(groupSkillCdInfo);
	}

	public int? GetExploreSkillId()
	{
		return (GetSkillData("塔防道具") as TrapDefenseBattleExploreSkillData)?.GetSkillId();
	}

	public void SetHasStartAkEvent(bool value)
	{
		HasStartAkEvent = value;
	}
}
