using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ChatTeamTipsContent : UiPanelBase
{
	private class EChildType
	{
		public const int TimeText = 0;

		public const int LeaveItem = 1;

		public const int LeaveText = 2;

		public const int EnterItem = 3;

		public const int EnterText = 4;
	}

	private ChatContentData? ChatContentData;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(ChatContentData data)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		ChatContentData = data;
		ChatChannelNoticeType noticeType = ChatContentData.NoticeType;
		if ((int)noticeType != 1)
		{
			if ((int)noticeType == 2)
			{
				UUIItem item = GetItem(1);
				UUIItem? item2 = GetItem(3);
				UUIText text = GetText(2);
				string senderPlayerName = ChatContentData.SenderPlayerName;
				item.SetUIActive(true);
				item2.SetUIActive(false);
				LguiUtil.Instance.SetLocalText(text, "PlayerLeaveTeam", new _003C_003Ez__ReadOnlySingleElementList<object>(senderPlayerName));
			}
		}
		else
		{
			UUIItem item3 = GetItem(1);
			UUIItem? item4 = GetItem(3);
			UUIText text2 = GetText(4);
			string senderPlayerName2 = ChatContentData.SenderPlayerName;
			item3.SetUIActive(false);
			item4.SetUIActive(true);
			LguiUtil.Instance.SetLocalText(text2, "PlayerEnterTeam", new _003C_003Ez__ReadOnlySingleElementList<object>(senderPlayerName2));
		}
		RefreshTimeText();
	}

	private void RefreshTimeText()
	{
		UUIText text = GetText(0);
		double timeStamp = ChatContentData.TimeStamp;
		double lastTimeStamp = ChatContentData.LastTimeStamp;
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (timeStamp - lastTimeStamp < (double)ChatModel.Instance.ShowTimeDifferent && lastTimeStamp != 0.0)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		DateTime dataFromTimeStamp = TimeUtil.Instance.GetDataFromTimeStamp(timeStamp);
		DateTime dataFromTimeStamp2 = TimeUtil.Instance.GetDataFromTimeStamp(serverTime);
		if (dataFromTimeStamp.Day == dataFromTimeStamp2.Day)
		{
			LguiUtil.Instance.SetLocalText(text, "HourText", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				dataFromTimeStamp.Hour.ToString("D2"),
				dataFromTimeStamp.Minute.ToString("D2")
			}));
			((UUIItem)text).SetUIActive(true);
		}
		else if (dataFromTimeStamp.Day != dataFromTimeStamp2.Day && dataFromTimeStamp.Year == dataFromTimeStamp2.Year)
		{
			LguiUtil.Instance.SetLocalText(text, "DayText", new _003C_003Ez__ReadOnlyArray<object>(new object[4]
			{
				dataFromTimeStamp.Month.ToString("D2"),
				dataFromTimeStamp.Day.ToString("D2"),
				dataFromTimeStamp.Hour.ToString("D2"),
				dataFromTimeStamp.Minute.ToString("D2")
			}));
			((UUIItem)text).SetUIActive(true);
		}
		else if (dataFromTimeStamp.Year != dataFromTimeStamp2.Year)
		{
			LguiUtil.Instance.SetLocalText(text, "YearText", new _003C_003Ez__ReadOnlyArray<object>(new object[5]
			{
				dataFromTimeStamp.Year.ToString(),
				dataFromTimeStamp.Month.ToString("D2"),
				dataFromTimeStamp.Day.ToString("D2"),
				dataFromTimeStamp.Hour.ToString("D2"),
				dataFromTimeStamp.Minute.ToString("D2")
			}));
			((UUIItem)text).SetUIActive(true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}
}
