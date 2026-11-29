using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityCorniceMeetingSettleDetailPanel : UiPanelBase
{
	private class EChildComponents
	{
		public const int TxtScore = 0;

		public const int TxtTime = 1;

		public const int ScoreNewRecordItem = 2;

		public const int TimeNewRecordItem = 3;

		public const int ScorePanelItem = 4;

		public const int TimePanelItem = 5;

		public const int TxtFailTipsItem = 6;
	}

	public CorniceChallengeEndNotify Data;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (Data == null)
		{
			return;
		}
		ActivityCorniceMeetingData currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		if (currentActivityData != null)
		{
			ActivityCorniceMeetingLevelEntryData levelEntryData = currentActivityData.GetLevelEntryData(Data.LevelPlayId);
			if (levelEntryData != null)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(0), "Text_ItemCost_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
				{
					levelEntryData.CurrentScore.ToString(),
					levelEntryData?.GetMaxScoreConfig()
				}));
				string timeString = TimeUtil.Instance.GetTimeString(Data.RemainingTime);
				GetText(1).SetText(timeString, true);
				GetItem(5).SetUIActive(levelEntryData.CurrentScore >= levelEntryData.GetMaxScoreConfig());
				GetItem(4).SetUIActive(levelEntryData.CurrentScore > 0);
				GetItem(3).SetUIActive(Data.NewRemainingTimeRecord && !Data.NewScoreRecord);
				GetItem(2).SetUIActive(Data.NewScoreRecord);
				GetItem(6).SetUIActive(false);
			}
		}
	}
}
