using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ActivityLinkageData : ActivityBaseData
{
	private const int ACTIVITYLINKAGE_RED_DOT_CACHE_KEY = 100;

	public Dictionary<int, ActivityLinkageTabData> TabDataMap { get; } = new Dictionary<int, ActivityLinkageTabData>();

	protected override void PhraseEx(ActivityData data)
	{
		ActivityLinkageData activityLinkageData = data.ActivityLinkageData;
		if (activityLinkageData == null || activityLinkageData.Data == null)
		{
			return;
		}
		foreach (ActivityLinkagePageData datum in activityLinkageData.Data)
		{
			if (!TabDataMap.TryGetValue(datum.PageActivityId, out ActivityLinkageTabData value))
			{
				value = new ActivityLinkageTabData();
			}
			value.TabId = datum.PageActivityId;
			value.StartTimeStamp = datum.StartTime;
			value.EndTimeStamp = datum.EndTime;
			value.IsReceive = datum.Receive;
			value.IsInShowTimeChange();
			TabDataMap[datum.PageActivityId] = value;
		}
	}

	public void ReceiveReward(int tabId)
	{
		if (!TabDataMap.TryGetValue(tabId, out ActivityLinkageTabData value))
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)72, "活动联合页领取奖励，页签数据错误", new ReadOnlySpan<(string, object)>(("tabId", (object)tabId)));
			return;
		}
		value.IsReceive = true;
		TabDataMap[tabId] = value;
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void ReadRedDot()
	{
		ActivityModel.Instance.SaveActivityData(Id, 100, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public override bool GetExDataRedPointShowState()
	{
		if (ActivityModel.Instance.GetActivityCacheData(Id, 0, 100, 0, 0) == 0)
		{
			return true;
		}
		List<ActivityLinkageTabData> list = new List<ActivityLinkageTabData>();
		foreach (ActivityLinkageTabData value in TabDataMap.Values)
		{
			if (value.IsInShowTime)
			{
				list.Add(value);
			}
		}
		foreach (ActivityLinkageTabData item in list)
		{
			if (!item.IsReceive)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsReceiveReward(int tabId)
	{
		if (!TabDataMap.TryGetValue(tabId, out ActivityLinkageTabData value))
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)72, "活动联动页页签id未找到", new ReadOnlySpan<(string, object)>(("tabId", (object)tabId)));
			return false;
		}
		return value.IsReceive;
	}

	public bool IsNeedShowTabsChange()
	{
		bool result = false;
		foreach (ActivityLinkageTabData value in TabDataMap.Values)
		{
			if (value.IsInShowTimeChange())
			{
				result = true;
			}
		}
		return result;
	}

	public List<ActivityLinkageTabData> GetTabInfoList()
	{
		IsNeedShowTabsChange();
		List<ActivityLinkageTabData> list = new List<ActivityLinkageTabData>();
		foreach (ActivityLinkageTabData value2 in TabDataMap.Values)
		{
			if (value2.IsInShowTime)
			{
				list.Add(value2);
			}
		}
		return NoLinq.OrderByDescendingThenByDescendingToList<ActivityLinkageTabData, int, int>((IEnumerable<ActivityLinkageTabData>)list, (Func<ActivityLinkageTabData, int>)((ActivityLinkageTabData tab) =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			ActivityLinkage value = ConfigActivityLinkageById.GetConfig(tab.TabId, true).Value;
			return value.Rank;
		}), (Func<ActivityLinkageTabData, int>)((ActivityLinkageTabData tab) => tab.TabId));
	}
}
