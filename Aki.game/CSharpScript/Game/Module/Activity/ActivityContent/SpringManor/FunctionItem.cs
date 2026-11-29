using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class FunctionItem : UiPanelBase
{
	private EFunctionState State;

	private ERedDotName? RedDotName;

	private readonly ESpringFunctionType FunctionType;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickFunction)) };
	}

	public FunctionItem(ESpringFunctionType functionType)
	{
		FunctionType = functionType;
	}

	protected override void OnStart()
	{
		Refresh();
		InitRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		DestroyRedDot();
	}

	private void InitRedDot()
	{
		SpringManorGameHandleBase gameplayData = SpringManorModel.Instance.GetGameplayData(FunctionType);
		RedDotName = gameplayData.GetRedDotName();
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.BindRedDot(RedDotName.Value, GetItem(9));
			return;
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void DestroyRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, GetItem(9));
		}
	}

	public void Refresh()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		RefreshState();
		SetLockState(State != EFunctionState.Unlock);
		switch (State)
		{
		case EFunctionState.LockBeforeTime:
		{
			string item = SpringManorModel.Instance?.GetFunctionUnlockRemainText(FunctionType);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "Spring26_Gameplay_TimeLock", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
			break;
		}
		case EFunctionState.LockAfterTime:
		{
			Nullable val = SpringManorConfig.Instance?.GetFunctionConfigById((int)FunctionType);
			int? num;
			if (!val.HasValue)
			{
				num = null;
			}
			else
			{
				SpringFestivalUnlock valueOrDefault = val.GetValueOrDefault();
				num = valueOrDefault.ConditionGroup;
			}
			int? num2 = num;
			Nullable val2 = ConditionConfig.Instance?.GetConditionGroupConfig(num2.Value);
			object obj;
			if (!val2.HasValue)
			{
				obj = null;
			}
			else
			{
				ConditionGroup valueOrDefault2 = val2.GetValueOrDefault();
				obj = valueOrDefault2.HintText;
			}
			string text = (string)obj;
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.ShowTextNew(text);
			}
			break;
		}
		case EFunctionState.Unlock:
		{
			SpringManorGameHandleBase gameplayData = SpringManorModel.Instance.GetGameplayData(FunctionType);
			int currentProgress = gameplayData.GetCurrentProgress();
			int totalProgress = gameplayData.GetTotalProgress();
			string textStringId = ((currentProgress >= totalProgress) ? "Spring26_GameProgress_Done" : "Spring26_GameProgress");
			LguiUtil.Instance.SetLocalTextNew(GetText(8), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				currentProgress.ToString(),
				totalProgress.ToString()
			}));
			break;
		}
		}
	}

	private void RefreshState()
	{
		SpringManorModel instance = SpringManorModel.Instance;
		if (instance.ActivityData.IsFunctionUnlocked(FunctionType))
		{
			State = EFunctionState.Unlock;
			return;
		}
		string functionUnlockRemainText = instance.GetFunctionUnlockRemainText(FunctionType);
		State = ((functionUnlockRemainText == null) ? EFunctionState.LockAfterTime : EFunctionState.LockBeforeTime);
	}

	private void SetLockState(bool isLock)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!isLock);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(isLock);
		}
		UUIItem? item3 = GetItem(7);
		if (item3 != null)
		{
			item3.SetUIActive(!isLock);
		}
		UUIItem? item4 = GetItem(1);
		if (item4 != null)
		{
			item4.SetUIActive(!isLock);
		}
		UUIItem? item5 = GetItem(2);
		if (item5 != null)
		{
			item5.SetUIActive(isLock);
		}
	}

	private void OnClickFunction()
	{
		if (State != EFunctionState.Unlock)
		{
			OnClickSkip();
		}
		else
		{
			SpringManorModel.Instance.GetGameplayData(FunctionType).EnterGame();
		}
	}

	private void OnClickSkip()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (State == EFunctionState.LockBeforeTime)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Spring26_Gameplay_TimeLimit");
			return;
		}
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		Nullable val = SpringManorConfig.Instance?.GetFunctionConfigById((int)FunctionType);
		ConditionConfig instance = ConditionConfig.Instance;
		SpringFestivalUnlock value = val.Value;
		int[] groupConditionIds = instance.GetGroupConditionIds(value.ConditionGroup);
		foreach (int conditionId in groupConditionIds)
		{
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(conditionId);
			int accessType = -1;
			Condition value2 = conditionConfig.Value;
			if (value2.AccessId != 0)
			{
				GetWayConfig instance2 = GetWayConfig.Instance;
				value2 = conditionConfig.Value;
				AccessPath value3 = instance2.GetConfigById(value2.AccessId).Value;
				accessType = value3.SkipName;
			}
			ActivityConditionData activityConditionData = new ActivityConditionData
			{
				ConditionId = conditionId
			};
			value2 = conditionConfig.Value;
			activityConditionData.ConditionTextId = value2.Description;
			activityConditionData.IsFinished = IsConditionFinished(conditionId);
			value2 = conditionConfig.Value;
			activityConditionData.AccessId = value2.AccessId;
			activityConditionData.AccessType = accessType;
			ActivityConditionData item = activityConditionData;
			list.Add(item);
		}
		value = val.Value;
		ConditionGroupData param = new ConditionGroupData(value.ConditionGroup, list);
		UiManager.Instance.OpenView(EUiViewName.CommonConditionView, param);
	}

	private bool IsConditionFinished(int conditionId)
	{
		return false;
	}
}
