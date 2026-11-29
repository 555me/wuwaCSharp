using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Ui;

public class ActivityDoubleRewardData : ActivityBaseData
{
	private int ConsumeUpCountInternal;

	private EDungeonType[]? UpDungeonTypeList;

	public int LeftUpCount => TotalUpCount - ConsumeUpCountInternal;

	private int TotalUpCount
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			DoubleRewardActivity value = ConfigDoubleRewardActivityById.GetConfig(Id, true).Value;
			return value.Count;
		}
	}

	public EActivityDoubleRewardType SubType
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			DoubleRewardActivity value = ConfigDoubleRewardActivityById.GetConfig(Id, true).Value;
			return (EActivityDoubleRewardType)value.Type;
		}
	}

	public string Prefab
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			DoubleRewardActivity value = ConfigDoubleRewardActivityById.GetConfig(Id, true).Value;
			return value.Prefab;
		}
	}

	public EDungeonType[] AdventureGuideUpList
	{
		get
		{
			if (UpDungeonTypeList == null)
			{
				switch (SubType)
				{
				case EActivityDoubleRewardType.Exp:
					UpDungeonTypeList = new EDungeonType[1] { EDungeonType.Simulation };
					break;
				case EActivityDoubleRewardType.Growth:
					UpDungeonTypeList = new EDungeonType[2]
					{
						EDungeonType.Mat,
						EDungeonType.Simulation
					};
					break;
				case EActivityDoubleRewardType.Sound:
					UpDungeonTypeList = new EDungeonType[1] { EDungeonType.NoSoundArea };
					break;
				default:
					UpDungeonTypeList = new EDungeonType[1] { EDungeonType.Simulation };
					break;
				}
			}
			return UpDungeonTypeList;
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		int leftUpCount = LeftUpCount;
		ConsumeUpCountInternal = data.DoubleInstActivityReward.GetDoubleInstRwdCount;
		if (leftUpCount != LeftUpCount && LeftUpCount == 0)
		{
			AdventureGuideController.Instance.UpdateAdventureNewSoundAreaTabRedDot();
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		if (LeftUpCount == 0)
		{
			return false;
		}
		int currentCrossDayIndex = TimeUtil.Instance.GetCurrentCrossDayIndex();
		return ActivityModel.Instance.GetActivityCacheDataByKey(Id, 0, currentCrossDayIndex) != 1;
	}

	protected override bool GetExDataFinishShowState()
	{
		return LeftUpCount == 0;
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}

	public void ReadDailyRedDot()
	{
		int currentCrossDayIndex = TimeUtil.Instance.GetCurrentCrossDayIndex();
		ActivityModel.Instance.SaveActivityDataByKey(Id, currentCrossDayIndex, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public int[] GetDungeonUpList(bool isInstance)
	{
		switch (SubType)
		{
		case EActivityDoubleRewardType.Exp:
			return new int[1] { 1 };
		case EActivityDoubleRewardType.Growth:
			return new int[2] { 1, 2 };
		case EActivityDoubleRewardType.Sound:
			if (isInstance)
			{
				return new int[1] { 6 };
			}
			return new int[1] { 3 };
		default:
			return new int[0];
		}
	}

	public (string, int, int) GetNumTxtAndParam()
	{
		return ((LeftUpCount > 0) ? "Reward_doubling_time" : "Reward_doubling_end", LeftUpCount, TotalUpCount);
	}

	public Tuple<string, int, int> GetFullTipNumTxtAndParam()
	{
		return new Tuple<string, int, int>((LeftUpCount > 0) ? "Reward_doubling_tips" : "Reward_doubling_end_tips", LeftUpCount, TotalUpCount);
	}

	public string GetFullTip()
	{
		Tuple<string, int, int> fullTipNumTxtAndParam = GetFullTipNumTxtAndParam();
		return StringUtils.FormatStaticBuilder(ConfigMultiTextLang.GetLocalTextNew(fullTipNumTxtAndParam.Item1, (string)null), new object[2] { fullTipNumTxtAndParam.Item2, fullTipNumTxtAndParam.Item3 });
	}

	public void JumpToDungeon()
	{
		AdventureGuideController.Instance.OpenGuideView(EUiTabViewName.NewSoundAreaView, (int)AdventureGuideUpList[0]);
	}
}
