using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityEntranceDescInfoData
{
	private Func<int, string> GetNameFunc;

	private Func<int, string> GetDescFunc;

	private Func<int, List<int>> GetRecommendElementFunc;

	public string GetName(int dataIndex)
	{
		if (GetNameFunc == null)
		{
			return string.Empty;
		}
		return GetNameFunc(dataIndex);
	}

	public string GetDesc(int dataIndex)
	{
		if (GetDescFunc == null)
		{
			return string.Empty;
		}
		return GetDescFunc(dataIndex);
	}

	public List<int> GetRecommendElement(int dataIndex)
	{
		if (GetRecommendElementFunc == null)
		{
			return new List<int>();
		}
		return GetRecommendElementFunc(dataIndex);
	}

	public static ActivityEntranceDescInfoData Create(Func<int, string> getNameFunc, Func<int, string> getDescFunc, Func<int, List<int>> getRecommendElementFunc)
	{
		return new ActivityEntranceDescInfoData
		{
			GetNameFunc = getNameFunc,
			GetDescFunc = getDescFunc,
			GetRecommendElementFunc = getRecommendElementFunc
		};
	}
}
