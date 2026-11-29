using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

public class MultiMotorTaskData
{
	public int TaskId;

	public readonly List<TItem> RewardList = new List<TItem>();

	private int LevelInternal;

	private int Champion;

	private int FirstRunner;

	private int PlayCount;

	private int SpeedLap;

	public EActivityTaskState Status = EActivityTaskState.Active;

	public bool IsRunning => Status == EActivityTaskState.Active;

	public bool IsFinished => Status == EActivityTaskState.FinishedAndUnclaimed;

	public bool IsReceived => Status == EActivityTaskState.FinishedAndClaimed;

	public int LevelId
	{
		get
		{
			return LevelInternal;
		}
		set
		{
			LevelInternal = value;
		}
	}

	public bool IsGlobalTask => LevelId < 0;

	public string DescString
	{
		get
		{
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0395: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_0376: Unknown result type (might be due to invalid IL or missing references)
			//IL_037b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			string text = "";
			if (IsGlobalTask)
			{
				Nullable motorGlobalTaskByTaskId = MultiMotorConfig.Instance.GetMotorGlobalTaskByTaskId(TaskId);
				if (!motorGlobalTaskByTaskId.HasValue)
				{
					return "";
				}
				OnlineMotorGlobalTask value = motorGlobalTaskByTaskId.Value;
				if (value.PlayCount != 0)
				{
					string text2 = text;
					value = motorGlobalTaskByTaskId.Value;
					text = text2 + ConfigMultiTextLang.GetLocalTextNew(value.PlayCountDes, (string)null);
					string text3 = text;
					string[] array = new string[2]
					{
						PlayCount.ToString(),
						null
					};
					value = motorGlobalTaskByTaskId.Value;
					array[1] = value.PlayCount.ToString();
					text = StringUtils.Format(text3, array);
				}
				value = motorGlobalTaskByTaskId.Value;
				if (value.SpeedLap != 0)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += ConfigMultiTextLang.GetLocalTextNew("MultiMotorTaskDesMiddle", (string)null);
					}
					string text4 = text;
					value = motorGlobalTaskByTaskId.Value;
					text = text4 + ConfigMultiTextLang.GetLocalTextNew(value.SpeedLapDes, (string)null);
					string text5 = text;
					string[] array2 = new string[2]
					{
						SpeedLap.ToString(),
						null
					};
					value = motorGlobalTaskByTaskId.Value;
					array2[1] = value.SpeedLap.ToString();
					text = StringUtils.Format(text5, array2);
				}
				value = motorGlobalTaskByTaskId.Value;
				if (value.Champion != 0)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += ConfigMultiTextLang.GetLocalTextNew("MultiMotorTaskDesMiddle", (string)null);
					}
					string text6 = text;
					value = motorGlobalTaskByTaskId.Value;
					text = text6 + ConfigMultiTextLang.GetLocalTextNew(value.ChampionDes, (string)null);
					string text7 = text;
					string[] array3 = new string[2]
					{
						Champion.ToString(),
						null
					};
					value = motorGlobalTaskByTaskId.Value;
					array3[1] = value.Champion.ToString();
					text = StringUtils.Format(text7, array3);
				}
				value = motorGlobalTaskByTaskId.Value;
				if (value.FirstRunner != 0)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += ConfigMultiTextLang.GetLocalTextNew("MultiMotorTaskDesMiddle", (string)null);
					}
					string text8 = text;
					value = motorGlobalTaskByTaskId.Value;
					text = text8 + ConfigMultiTextLang.GetLocalTextNew(value.FirstRunnerDes, (string)null);
					string text9 = text;
					string[] array4 = new string[2]
					{
						FirstRunner.ToString(),
						null
					};
					value = motorGlobalTaskByTaskId.Value;
					array4[1] = value.FirstRunner.ToString();
					text = StringUtils.Format(text9, array4);
				}
			}
			else
			{
				Nullable motorLevelTaskByTaskId = MultiMotorConfig.Instance.GetMotorLevelTaskByTaskId(TaskId);
				if (!motorLevelTaskByTaskId.HasValue)
				{
					return "";
				}
				OnlineMotorLevelTask value2 = motorLevelTaskByTaskId.Value;
				if (value2.PlayCount != 0)
				{
					string text10 = text;
					value2 = motorLevelTaskByTaskId.Value;
					text = text10 + ConfigMultiTextLang.GetLocalTextNew(value2.PlayCountDes, (string)null);
					string text11 = text;
					string[] array5 = new string[2]
					{
						PlayCount.ToString(),
						null
					};
					value2 = motorLevelTaskByTaskId.Value;
					array5[1] = value2.PlayCount.ToString();
					text = StringUtils.Format(text11, array5);
				}
				value2 = motorLevelTaskByTaskId.Value;
				if (value2.SpeedLap != 0)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += ConfigMultiTextLang.GetLocalTextNew("MultiMotorTaskDesMiddle", (string)null);
					}
					string text12 = text;
					value2 = motorLevelTaskByTaskId.Value;
					text = text12 + ConfigMultiTextLang.GetLocalTextNew(value2.SpeedLapDes, (string)null);
					string text13 = text;
					string[] array6 = new string[2]
					{
						SpeedLap.ToString(),
						null
					};
					value2 = motorLevelTaskByTaskId.Value;
					array6[1] = value2.SpeedLap.ToString();
					text = StringUtils.Format(text13, array6);
				}
				value2 = motorLevelTaskByTaskId.Value;
				if (value2.Champion != 0)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += ConfigMultiTextLang.GetLocalTextNew("MultiMotorTaskDesMiddle", (string)null);
					}
					string text14 = text;
					value2 = motorLevelTaskByTaskId.Value;
					text = text14 + ConfigMultiTextLang.GetLocalTextNew(value2.ChampionDes, (string)null);
					string text15 = text;
					string[] array7 = new string[2]
					{
						Champion.ToString(),
						null
					};
					value2 = motorLevelTaskByTaskId.Value;
					array7[1] = value2.Champion.ToString();
					text = StringUtils.Format(text15, array7);
				}
				value2 = motorLevelTaskByTaskId.Value;
				if (value2.FirstRunner != 0)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text += ConfigMultiTextLang.GetLocalTextNew("MultiMotorTaskDesMiddle", (string)null);
					}
					string text16 = text;
					value2 = motorLevelTaskByTaskId.Value;
					text = text16 + ConfigMultiTextLang.GetLocalTextNew(value2.FirstRunnerDes, (string)null);
					string text17 = text;
					string[] array8 = new string[2]
					{
						FirstRunner.ToString(),
						null
					};
					value2 = motorLevelTaskByTaskId.Value;
					array8[1] = value2.FirstRunner.ToString();
					text = StringUtils.Format(text17, array8);
				}
			}
			return text;
		}
	}

	public MultiMotorTaskData(int taskId)
	{
		TaskId = taskId;
	}

	public void RefreshByTaskInfo(OnlineMotorTask taskInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		ActivityTaskState state = taskInfo.State;
		switch ((int)state)
		{
		case 0:
			Status = EActivityTaskState.Active;
			break;
		case 2:
			Status = EActivityTaskState.FinishedAndClaimed;
			break;
		case 1:
			Status = EActivityTaskState.FinishedAndUnclaimed;
			break;
		}
		Champion = taskInfo.Champion;
		FirstRunner = taskInfo.FirstRunner;
		PlayCount = taskInfo.PlayCount;
		SpeedLap = taskInfo.SpeedLap;
		if (IsGlobalTask)
		{
			Nullable motorGlobalTaskByTaskId = MultiMotorConfig.Instance.GetMotorGlobalTaskByTaskId(TaskId);
			if (motorGlobalTaskByTaskId.HasValue)
			{
				RewardList.Clear();
				List<TItem> rewardList = RewardList;
				RewardConfig instance = RewardConfig.Instance;
				OnlineMotorGlobalTask value = motorGlobalTaskByTaskId.Value;
				rewardList.AddRange(instance.GetDropPackagePreviewItemList(value.DropId));
			}
		}
		else
		{
			Nullable motorLevelTaskByTaskId = MultiMotorConfig.Instance.GetMotorLevelTaskByTaskId(TaskId);
			if (motorLevelTaskByTaskId.HasValue)
			{
				RewardList.Clear();
				List<TItem> rewardList2 = RewardList;
				RewardConfig instance2 = RewardConfig.Instance;
				OnlineMotorLevelTask value2 = motorLevelTaskByTaskId.Value;
				rewardList2.AddRange(instance2.GetDropPackagePreviewItemList(value2.DropId));
			}
		}
	}

	public void RefreshState(EActivityTaskState state)
	{
		Status = state;
	}
}
