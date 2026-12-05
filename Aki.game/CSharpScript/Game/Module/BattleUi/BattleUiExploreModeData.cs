using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Module.InstanceDungeon;

namespace CSharpScript.Game.Module.BattleUi;

public class BattleUiExploreModeData
{
	private const int TIMER_INTERVAL = 1000;

	[StaticVariableRuleIgnore]
	private static readonly string[] ActionNames = new string[5] { "攻击", "技能1", "幻象2", "瞄准", "大招" };

	private bool IsAutoSwitch = true;

	private TimerHandle? Timer;

	private bool IsInExploreMode;

	private bool IsInForbiddenDungeon;

	private readonly Dictionary<string, int> ActionNameMap = new Dictionary<string, int>();

	private readonly List<bool> IsPressingList = new List<bool>();

	private float OpenExploreModeTime;

	private float WaitingTime = 3000f;

	private bool IsGuiding;

	private bool IsBossFight;

	public void Init()
	{
		WaitingTime = ConfigCommonParamById.GetIntConfig("ExploreModeWaitTime").Value;
		for (int i = 0; i < ActionNames.Length; i++)
		{
			string key = ActionNames[i];
			IsPressingList.Add(item: false);
			ActionNameMap[key] = i;
		}
		bool isAutoSwitchSkillButtonMode = BattleUiModel.Instance.GetIsAutoSwitchSkillButtonMode();
		SetAutoSwitch(isAutoSwitchSkillButtonMode);
	}

	public void OnLeaveLevel()
	{
	}

	public void Clear()
	{
		SetAutoSwitch(isOpen: false);
	}

	public IReadOnlyList<string> GetActionNames()
	{
		return ActionNames;
	}

	public bool GetIsInExploreMode()
	{
		return IsInExploreMode;
	}

	public void SetAutoSwitch(bool isOpen)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		IsAutoSwitch = false;
		if (IsAutoSwitch)
		{
			if (Timer == null)
			{
				Timer = TimerSystem.Instance.Forever((TTimerAction)OnTimer, 1000f, 1f, (Stat)null, (string)null, true);
			}
			return;
		}
		DestroyTimer();
		if (IsInExploreMode)
		{
			IsInExploreMode = false;
			EventSystem.Instance.Emit(EEventName.BattleUiExploreModeChanged, p1: false);
		}
	}

	public void EnterBattleMode()
	{
		if (IsInExploreMode)
		{
			IsInExploreMode = false;
			EventSystem.Instance.Emit(EEventName.BattleUiExploreModeChanged, p1: false);
		}
	}

	public void DelayExitBattleMode()
	{
		OpenExploreModeTime = (float)Time.Instance.WorldTime + WaitingTime;
	}

	public void UpdateGuidingState(bool isGuiding)
	{
		IsGuiding = isGuiding;
		if (isGuiding)
		{
			EnterBattleMode();
		}
		else
		{
			DelayExitBattleMode();
		}
	}

	public void UpdateBossState(bool isBossFight)
	{
		IsBossFight = isBossFight;
		if (isBossFight)
		{
			EnterBattleMode();
		}
		else
		{
			DelayExitBattleMode();
		}
	}

	public void InputAction(string actionName, bool isPress)
	{
		if (ActionNameMap.TryGetValue(actionName, out var value))
		{
			IsPressingList[value] = isPress;
			if (isPress || !IsInExploreMode)
			{
				EnterBattleMode();
				DelayExitBattleMode();
			}
		}
	}

	public void BeHit(Entity entity)
	{
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData?.EntityHandle != null && (object)curRoleData.EntityHandle.Entity == entity)
		{
			EnterBattleMode();
			DelayExitBattleMode();
		}
	}

	public void UpdateDungeonState()
	{
		IsInForbiddenDungeon = CheckInForbiddenDungeon();
		if (IsInForbiddenDungeon && IsInExploreMode)
		{
			EnterBattleMode();
		}
	}

	private void OnTimer(float _)
	{
		if (!IsAutoSwitch || IsInExploreMode || IsInForbiddenDungeon || Time.Instance.WorldTime < (double)OpenExploreModeTime || IsGuiding || IsBossFight)
		{
			return;
		}
		foreach (bool isPressing in IsPressingList)
		{
			if (isPressing)
			{
				int count = IsPressingList.Count;
				for (int i = 0; i < count; i++)
				{
					IsPressingList[i] = false;
				}
				DelayExitBattleMode();
				return;
			}
		}
		BattleUiRoleData curRoleData = BattleUiModel.Instance.GetCurRoleData();
		if (curRoleData != null && !(!curRoleData.EntityHandle) && !IsAiming(curRoleData))
		{
			IsInExploreMode = true;
			EventSystem.Instance.Emit(EEventName.BattleUiExploreModeChanged, p1: true);
		}
	}

	private bool IsAiming(BattleUiRoleData curRoleData)
	{
		return ((Entity)curRoleData.EntityHandle.Entity).GetComponent<CharacterUnifiedStateComponent>().DirectionState == ECharDirectionState.AimDirection;
	}

	private bool CheckInForbiddenDungeon()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
		if (instanceId == 0)
		{
			return false;
		}
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
		return value.InstSubType == 7;
	}

	private void DestroyTimer()
	{
		if (Timer != null)
		{
			TimerSystem.Instance.Remove(Timer);
			Timer = null;
		}
	}
}
