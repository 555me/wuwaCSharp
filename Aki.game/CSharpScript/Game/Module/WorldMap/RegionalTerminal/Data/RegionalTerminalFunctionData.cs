using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal.Data;

public class RegionalTerminalFunctionData : RegionalTerminalGameplayData
{
	public override void TerminalFunction(Action<bool>? callback = null)
	{
		FunctionController.Instance.OpenFunctionRelateView((EFunctionType)GameplayId);
		callback?.Invoke(obj: true);
	}

	public override void BarFunction()
	{
		if (GetLockState())
		{
			RegionalTerminalController.Instance.OpenTerminalOverviewView(Id);
		}
		else
		{
			TerminalFunction();
		}
	}

	public override bool GetShowState()
	{
		return FunctionModel.Instance.IsShow(GameplayId);
	}

	public override ERedDotName? GetRedDotName()
	{
		if (GetLockState())
		{
			return null;
		}
		return FunctionModel.Instance.GetFunctionItemRedDotName(GameplayId);
	}

	public override int GetRedDotId()
	{
		return 0;
	}

	public override bool GetRedDotState()
	{
		if (GetLockState())
		{
			return false;
		}
		ERedDotName? redDotName = GetRedDotName();
		if (!redDotName.HasValue)
		{
			return false;
		}
		RedDotBase redDot = RedDotModel.Instance.GetRedDot(redDotName.Value);
		if (redDot == null)
		{
			return false;
		}
		if (redDot.IsRedDotActive())
		{
			return true;
		}
		return false;
	}

	public override bool GetLockState()
	{
		return !FunctionModel.Instance.IsOpen(GameplayId);
	}

	public override IRegionalTerminalViewParams GetViewParams()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Nullable functionCondition = FunctionConfig.Instance.GetFunctionCondition(GameplayId);
		bool lockState = GetLockState();
		RegionalTerminalViewParams regionalTerminalViewParams = new RegionalTerminalViewParams
		{
			ShowLockPanel = lockState,
			ShowButton = !lockState,
			LockClickFunc = OpenFunctionConditionView
		};
		FunctionCondition value = functionCondition.Value;
		object lockTxtId;
		if (value.OpenConditionId <= 0)
		{
			lockTxtId = "";
		}
		else
		{
			value = functionCondition.Value;
			lockTxtId = LevelGeneralCommons.GetConditionGroupHintText(value.OpenConditionId) ?? "";
		}
		regionalTerminalViewParams.LockTxtId = (string?)lockTxtId;
		AreaTerminal gameplayConfig = GetGameplayConfig();
		regionalTerminalViewParams.ButtonTxtId = gameplayConfig.UnlockButtonText;
		return regionalTerminalViewParams;
	}

	private void OpenFunctionConditionView()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		FunctionCondition value = FunctionConfig.Instance.GetFunctionCondition(GameplayId).Value;
		int openConditionId = value.OpenConditionId;
		int[] groupConditionIds = ConditionConfig.Instance.GetGroupConditionIds(openConditionId);
		foreach (int conditionId in groupConditionIds)
		{
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
			if (!conditionConfig.HasValue)
			{
				continue;
			}
			int accessType = -1;
			Condition value2 = conditionConfig.Value;
			if (string.IsNullOrEmpty(value2.Description))
			{
				continue;
			}
			value2 = conditionConfig.Value;
			if (value2.AccessId > 0)
			{
				GetWayConfig instance = GetWayConfig.Instance;
				value2 = conditionConfig.Value;
				Nullable configById = instance.GetConfigById(value2.AccessId);
				int num;
				if (!configById.HasValue)
				{
					num = -1;
				}
				else
				{
					AccessPath valueOrDefault = configById.GetValueOrDefault();
					num = valueOrDefault.SkipName;
				}
				accessType = num;
			}
			ActivityConditionData activityConditionData = new ActivityConditionData
			{
				ConditionId = conditionId
			};
			value2 = conditionConfig.Value;
			activityConditionData.ConditionTextId = value2.Description;
			activityConditionData.IsFinished = RegionalTerminalModel.Instance.GetFuncIdConditionFinishedState(GameplayId, conditionId);
			value2 = conditionConfig.Value;
			activityConditionData.AccessId = value2.AccessId;
			activityConditionData.AccessType = accessType;
			ActivityConditionData item = activityConditionData;
			list.Add(item);
		}
		ConditionGroupData param = new ConditionGroupData(openConditionId, list);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}
}
