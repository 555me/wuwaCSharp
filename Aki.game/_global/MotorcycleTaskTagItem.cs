using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleTaskTagItem : UiPanelBase
{
	private class EMotorTaskTabItemComponent
	{
		public const int SprTagBg = 0;

		public const int RepeatItem = 1;

		public const int TimeItem = 2;

		public const int TxtTag = 3;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
	}

	public void Refresh(MotorTechTaskNode node)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		GetItem(1).SetUIActive(node.Type == EMotorTechTaskType.Loop);
		GetItem(2).SetUIActive(node.Type == EMotorTechTaskType.Limited);
		if (node.Type == EMotorTechTaskType.Limited)
		{
			long endTime = node.EndTime;
			double serverTime = TimeUtil.Instance.GetServerTime();
			double num = Math.Max((double)endTime - serverTime, 1.0);
			ETimeType[] timeTypeData = GetTimeTypeData(num);
			string text = TimeUtil.Instance.GetCountDownDataFormat2(num, timeTypeData[0], timeTypeData[1]).CountDownText ?? "";
			GetText(3).SetText(StringUtils.Format("{0}", new string[1] { text }), true);
		}
		else if (node.Type == EMotorTechTaskType.Loop)
		{
			int num2 = node.RewardInfo.WaitRewardCount + node.RewardInfo.RewardedCount;
			int maxRewardCount = node.RewardInfo.MaxRewardCount;
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "MotorBike_TechCube_RepeatStatus", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, maxRewardCount }));
		}
		UUISprite sprite = GetSprite(0);
		bool flag = node.Type == EMotorTechTaskType.Loop;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
	}

	private ETimeType[] GetTimeTypeData(double remainTime)
	{
		if (remainTime > 86400.0)
		{
			return new ETimeType[2]
			{
				(ETimeType)3,
				(ETimeType)2
			};
		}
		if (remainTime > 3600.0)
		{
			return new ETimeType[2]
			{
				(ETimeType)2,
				(ETimeType)1
			};
		}
		if (remainTime > 60.0)
		{
			return new ETimeType[2]
			{
				(ETimeType)1,
				default
			};
		}
		return new ETimeType[2];
	}
}
