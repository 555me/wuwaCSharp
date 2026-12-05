using System;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityEntranceDropDownContentData
{
	private int DataIndex;

	private Func<int, string>? GetTogOptionTextFunc;

	private Func<int, string>? GetDropDownTextFunc;

	private Func<int, int>? GetRecommendLevelFunc;

	private Action<ActivityInstanceEntranceData, int>? GetOnSelectCallBackFunc;

	public int GetDataIndex()
	{
		return DataIndex;
	}

	public string GetTogOptionText()
	{
		if (GetTogOptionTextFunc == null)
		{
			return string.Empty;
		}
		return GetTogOptionTextFunc(DataIndex);
	}

	public string GetDropDownText()
	{
		if (GetDropDownTextFunc == null)
		{
			return string.Empty;
		}
		return GetDropDownTextFunc(DataIndex);
	}

	public int GetRecommendLevel()
	{
		if (GetRecommendLevelFunc == null)
		{
			return 0;
		}
		return GetRecommendLevelFunc(DataIndex);
	}

	public Action<ActivityInstanceEntranceData, int> GetOnSelectCallBack()
	{
		return GetOnSelectCallBackFunc;
	}

	public static ActivityEntranceDropDownContentData Create(int dataIndex, Func<int, string> getTogOptionTextFunc, Func<int, string> getDropDownTextFunc, Func<int, int> getRecommendLevelFunc, Action<ActivityInstanceEntranceData, int> getOnSelectCallBack)
	{
		return new ActivityEntranceDropDownContentData
		{
			DataIndex = dataIndex,
			GetTogOptionTextFunc = getTogOptionTextFunc,
			GetDropDownTextFunc = getDropDownTextFunc,
			GetRecommendLevelFunc = getRecommendLevelFunc,
			GetOnSelectCallBackFunc = getOnSelectCallBack
		};
	}
}
