using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourSettleView : UiViewBase
{
	public interface IMotorParkourSettleViewData
	{
		MotorParkourLevelData LevelData { get; set; }

		bool IsNewRecord { get; set; }

		int MyScoreTime { get; set; }
	}

	public class MotorParkourSettleViewData : IMotorParkourSettleViewData
	{
		public MotorParkourLevelData LevelData { get; set; }

		public bool IsNewRecord { get; set; }

		public int MyScoreTime { get; set; }
	}

	private class EComponents
	{
		public const int ItemFirstBg = 0;

		public const int ItemSecondBg = 1;

		public const int ItemThirdBg = 2;

		public const int ItemNormalBg = 3;

		public const int BtnReChallenge = 4;

		public const int BtnExit = 5;

		public const int ItemFirstNum = 6;

		public const int ItemSecondNum = 7;

		public const int ItemThirdNum = 8;

		public const int TextMyScoreTime = 9;

		public const int ItemNewRecord = 10;

		public const int TextBestRecordTime = 11;

		public const int TextFirstName = 12;

		public const int TextFirstTime = 13;

		public const int TextSecondName = 14;

		public const int TextSecondTime = 15;

		public const int TextThirdName = 16;

		public const int TextThirdTime = 17;
	}

	public MotorParkourSettleView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnReChallengeBtnClick));
		num++;
		span2[num] = (5, new Action(OnExitBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		IMotorParkourSettleViewData motorParkourSettleViewData = OpenParam as IMotorParkourSettleViewData;
		MotorParkourLevelData levelData = motorParkourSettleViewData.LevelData;
		bool isNewRecord = motorParkourSettleViewData.IsNewRecord;
		List<MotorParkourRankData> newRankList = levelData.GetNewRankList(motorParkourSettleViewData.MyScoreTime);
		int num = newRankList.FindIndex((MotorParkourRankData rankData) => rankData.IsOwn) + 1;
		GetItem(0).SetUIActive(num == 1);
		GetItem(1).SetUIActive(num == 2);
		GetItem(2).SetUIActive(num == 3);
		GetItem(3).SetUIActive(num > 3);
		GetItem(6).SetUIActive(num == 1);
		GetItem(7).SetUIActive(num == 2);
		GetItem(8).SetUIActive(num == 3);
		for (int num2 = 0; num2 < 3; num2++)
		{
			MotorParkourRankData motorParkourRankData = newRankList[num2];
			if (motorParkourRankData.IsOwn)
			{
				string playerName = FunctionModel.Instance.GetPlayerName();
				UUIText? text = GetText(12 + num2 * 2);
				if (text != null)
				{
					text.SetText(playerName, true);
				}
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(12 + num2 * 2), motorParkourRankData.Name);
			}
			string remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat5((double)motorParkourRankData.Time * TimeUtil.Instance.Millisecond);
			UUIText? text2 = GetText(13 + num2 * 2);
			if (text2 != null)
			{
				text2.SetText(remainTimeDataFormat, true);
			}
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(isNewRecord);
		}
		string remainTimeDataFormat2 = TimeUtil.Instance.GetRemainTimeDataFormat5((double)motorParkourSettleViewData.MyScoreTime * TimeUtil.Instance.Millisecond);
		UUIText? text3 = GetText(9);
		if (text3 != null)
		{
			text3.SetText(remainTimeDataFormat2, true);
		}
		string remainTimeDataFormat3 = TimeUtil.Instance.GetRemainTimeDataFormat5((double)levelData.BestRecordTime * TimeUtil.Instance.Millisecond);
		UUIText? text4 = GetText(11);
		if (text4 != null)
		{
			text4.SetText(remainTimeDataFormat3, true);
		}
	}

	private void OnReChallengeBtnClick()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonEntranceController.Instance.RestartInstanceDungeon();
	}

	private void OnExitBtnClick()
	{
		MotorParkourController.Instance.IsNeedShowMotorParkourMainView = true;
		MotorParkourController.Instance.LeaveInstanceDungeon();
	}
}
