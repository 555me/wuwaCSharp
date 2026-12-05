using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;

public class MotorDecalLinkMainViewModel
{
	private int ActivityIdPrivate;

	public int HelpId;

	public string CaptionTitle = "";

	public List<MotorDecalLinkIpViewModel> IpList = new List<MotorDecalLinkIpViewModel>();

	public int CurrentIpIndex;

	public string ProgressText = "";

	public int ProgressCompletedCount;

	public int ProgressTotalCount;

	public bool HasFirstRead;

	public bool HasRewardCanReceive;

	public int ActivityId => ActivityIdPrivate;

	public void InitFromActivityDataIfNot(MotorDecalLinkData activityData)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		int num = activityData?.Id ?? 0;
		if (ActivityIdPrivate != num)
		{
			ActivityIdPrivate = num;
			HelpId = activityData?.GetHelpId() ?? 0;
			CaptionTitle = ((activityData != null) ? activityData.GetTitleTextId() : "");
			IReadOnlyList<MotorDecalIp> ipConfigListByActivityId = MotorDecalLinkConfig.Instance.GetIpConfigListByActivityId(num);
			List<int> list = new List<int>();
			for (int i = 0; i < ipConfigListByActivityId.Count; i++)
			{
				MotorDecalIp config = ipConfigListByActivityId[i];
				MotorDecalLinkIpViewModel motorDecalLinkIpViewModel = new MotorDecalLinkIpViewModel();
				motorDecalLinkIpViewModel.InitFromConfig(config, i);
				motorDecalLinkIpViewModel.ActivityId = num;
				IpList.Add(motorDecalLinkIpViewModel);
				list.Add(config.Id);
			}
			MotorDecalLinkUtil.Debug("MainViewModel初始化", ("ipList", (object)list));
			SelectIpIndex(0);
		}
	}

	public void SelectIpIndex(int index)
	{
		if (index >= 0 && index < IpList.Count)
		{
			CurrentIpIndex = index;
		}
	}

	public void MoveSelectIpIndex(int delta)
	{
		int num = CurrentIpIndex + delta;
		num %= IpList.Count;
		if (num < 0)
		{
			num += IpList.Count;
		}
		SelectIpIndex(num);
	}

	public void RefreshIpTaskStates(Dictionary<int, ActivityTaskData> activityQuestData)
	{
		foreach (MotorDecalLinkIpViewModel ip in IpList)
		{
			ip.RefreshTaskStates(activityQuestData);
		}
		RefreshProgress(activityQuestData);
	}

	private void RefreshProgress(Dictionary<int, ActivityTaskData> activityQuestData)
	{
		ProgressTotalCount = activityQuestData.Count;
		ProgressCompletedCount = 0;
		foreach (KeyValuePair<int, ActivityTaskData> activityQuestDatum in activityQuestData)
		{
			if (activityQuestDatum.Value.Status == EActivityTaskState.FinishedAndClaimed)
			{
				ProgressCompletedCount++;
			}
		}
		ProgressText = ProgressCompletedCount + "/" + ProgressTotalCount;
	}

	public MotorDecalLinkIpViewModel? GetCurrentIpViewModel()
	{
		if (CurrentIpIndex < 0 || CurrentIpIndex >= IpList.Count)
		{
			return null;
		}
		return IpList[CurrentIpIndex];
	}
}
