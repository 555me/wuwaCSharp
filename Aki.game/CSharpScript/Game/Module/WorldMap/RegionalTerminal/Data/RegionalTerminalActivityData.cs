using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.ResManager;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal.Data;

public class RegionalTerminalActivityData : RegionalTerminalGameplayData
{
	private ActivityBaseData? ActivityBaseData => ActivityModel.Instance.GetActivityById(GameplayId);

	public override void TerminalFunction(Action<bool>? callback = null)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityBaseData == null)
		{
			callback?.Invoke(obj: false);
			return;
		}
		if (!GetShowState())
		{
			callback?.Invoke(obj: false);
			return;
		}
		AreaTerminalActivitySkipLogEvent areaTerminalActivitySkipLogEvent = new AreaTerminalActivitySkipLogEvent();
		areaTerminalActivitySkipLogEvent.i_id = Id;
		if (ActivityBaseData.CanPreOpen() && !ActivityBaseData.IsUnLock())
		{
			ActivityController.Instance.OpenActivityById(ActivityBaseData.Id);
			callback?.Invoke(obj: true);
			areaTerminalActivitySkipLogEvent.i_type = 3;
			LogReportController.Instance.LogReport(areaTerminalActivitySkipLogEvent);
		}
		else if (!SubPackageDownLoadModel.Instance.CheckActivityTeleportHaveSubPackage(ActivityBaseData.Id))
		{
			Activity value = ActivityBaseData.LocalConfig.Value;
			int[] downLoadSubPackageListArray = value.GetDownLoadSubPackageListArray();
			int[] array = downLoadSubPackageListArray;
			foreach (int id in array)
			{
				Nullable downLoadSubPackageById = SubPackageConfig.Instance.GetDownLoadSubPackageById(id);
				if (!downLoadSubPackageById.HasValue)
				{
					continue;
				}
				DownLoadSubPackage value2 = downLoadSubPackageById.Value;
				int[] areaArray = value2.GetAreaArray();
				foreach (int blockId in areaArray)
				{
					if (ResourceManagerController.Instance.IsNeedReOpenMap(blockId))
					{
						SubPackageDownLoadModel.Instance.OpenBlockNeedReLoginConfirm();
						return;
					}
				}
			}
			SubPackageDownLoadModel instance = SubPackageDownLoadModel.Instance;
			value = ActivityBaseData.LocalConfig.Value;
			instance.OpenSubPackageDownLoadConfirmBySubPackageIds(value.AreaTips, new List<int>(downLoadSubPackageListArray));
		}
		else
		{
			ActivityController.Instance.OpenActivityContentView(ActivityBaseData);
			callback?.Invoke(obj: true);
			if (ActivityBaseData.GetPreGuideQuestFinishState())
			{
				areaTerminalActivitySkipLogEvent.i_type = 4;
			}
			else
			{
				areaTerminalActivitySkipLogEvent.i_type = 2;
			}
			LogReportController.Instance.LogReport(areaTerminalActivitySkipLogEvent);
		}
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
		return ActivityModel.Instance.IsActivityOpen(GameplayId);
	}

	public override ERedDotName? GetRedDotName()
	{
		if (GetLockState())
		{
			return null;
		}
		return ActivityBaseData?.GetExternalButtonRedPointName() ?? ((ERedDotName?)null);
	}

	public override int GetRedDotId()
	{
		return ActivityBaseData?.GetExternalButtonRedPointId() ?? 0;
	}

	public override bool GetRedDotState()
	{
		if (GetLockState())
		{
			return false;
		}
		return ActivityBaseData?.GetExternalButtonRedPointState() ?? false;
	}

	public override bool GetLockState()
	{
		if (!GetShowState())
		{
			return true;
		}
		return !(ActivityBaseData?.IsUnLock() ?? false);
	}

	public override IRegionalTerminalViewParams GetViewParams()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		bool lockState = GetLockState();
		bool flag = ActivityBaseData.CanPreOpen() & lockState;
		bool flag2 = ActivityBaseData.HasPreOpenCondition();
		bool flag3 = !flag & lockState;
		int num = 0;
		if (!flag2)
		{
			num = ActivityBaseData.ConditionGroupId;
		}
		else if (!flag)
		{
			num = ActivityBaseData.PreOpenConditionGroupId;
		}
		RegionalTerminalViewParams regionalTerminalViewParams = new RegionalTerminalViewParams
		{
			ShowLockPanel = flag3,
			ShowButton = !flag3,
			LockClickFunc = () =>
			{
				ActivityController.Instance.OpenActivityConditionView(ActivityBaseData.Id);
				AreaTerminalActivitySkipLogEvent logData = new AreaTerminalActivitySkipLogEvent
				{
					i_id = Id,
					i_type = 1
				};
				LogReportController.Instance.LogReport(logData);
			},
			LockTxtId = ((num > 0) ? (LevelGeneralCommons.GetConditionGroupHintText(num) ?? "") : "")
		};
		string buttonTxtId;
		if (!flag)
		{
			AreaTerminal gameplayConfig = GetGameplayConfig();
			buttonTxtId = gameplayConfig.UnlockButtonText;
		}
		else
		{
			buttonTxtId = "Terminal_Area_UnlockInAdvance";
		}
		regionalTerminalViewParams.ButtonTxtId = buttonTxtId;
		return regionalTerminalViewParams;
	}

	public override List<TItem>? GetRewardPreviewList()
	{
		List<TItem> rewardPreviewList = base.GetRewardPreviewList();
		if (rewardPreviewList != null && rewardPreviewList.Count > 0)
		{
			return rewardPreviewList;
		}
		List<TItem> list = ActivityBaseData?.GetPreviewReward();
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		return list;
	}
}
