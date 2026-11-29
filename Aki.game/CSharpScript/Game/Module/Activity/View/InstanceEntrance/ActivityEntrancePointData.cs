using System;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityEntrancePointData
{
	private int CurrentPoint;

	private int LimitPoint;

	private ERedDotName? RedDotName;

	private int RedDotId;

	private IActivityRewardViewData? RewardData;

	private Action? PointRewardBtnClickCallBack;

	private Func<string>? GetScoreDescCallBack;

	public int GetCurrentPoint()
	{
		return CurrentPoint;
	}

	public ERedDotName? GetRedDotName()
	{
		return RedDotName;
	}

	public int GetRedDotId()
	{
		return RedDotId;
	}

	public Action? GetPointRewardBtnClickCallBack()
	{
		return PointRewardBtnClickCallBack;
	}

	public int GetLimitPoint()
	{
		return LimitPoint;
	}

	public IActivityRewardViewData? GetRewardData()
	{
		return RewardData;
	}

	public string GetScoreDesc()
	{
		if (GetScoreDescCallBack == null)
		{
			return string.Empty;
		}
		return GetScoreDescCallBack();
	}

	public static ActivityEntrancePointData Create(int currentPoint, int limitPoint, ERedDotName? redDotName, int redDotId, IActivityRewardViewData? rewardData, Func<string>? getScoreDescCallBack, Action? pointRewardBtnClickCallBack)
	{
		return new ActivityEntrancePointData
		{
			CurrentPoint = currentPoint,
			RedDotName = redDotName,
			RedDotId = redDotId,
			LimitPoint = limitPoint,
			RewardData = rewardData,
			GetScoreDescCallBack = getScoreDescCallBack,
			PointRewardBtnClickCallBack = pointRewardBtnClickCallBack
		};
	}
}
