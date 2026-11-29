using System;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityEntranceSelectItemBaseData
{
	private bool SelectState;

	private int DataIndex;

	private int UiLogicIndex;

	private Func<int, string>? GetNameFunc;

	private Func<int, string>? GetDescFunc;

	private Func<int, string>? GetSubTitleFunc;

	private Func<int, bool>? GetLockStateFunc;

	private Func<int, string>? GetUnlockDescFunc;

	private Func<int, int>? GetInstanceDungeonIdFunc;

	private Func<int, bool>? GetFinishStateFunc;

	private Func<int, int>? GetRecommendLevelFunc;

	private Func<int, bool>? GetRedDotStateFunc;

	private Func<int, int>? GetDefaultDifficultIndexFunc;

	private Func<int, string>? GetBgPathFunc;

	private Action<int>? ClickCallBack;

	private ActivityEntranceSelectItemSubData[] SubDataList = Array.Empty<ActivityEntranceSelectItemSubData>();

	public bool GetSelectState()
	{
		return SelectState;
	}

	public void SetSelectState(bool selectState)
	{
		SelectState = selectState;
	}

	public int GetUiLogicIndex()
	{
		return UiLogicIndex;
	}

	public ActivityEntranceSelectItemSubData[] GetSubDataList()
	{
		return SubDataList;
	}

	public int GetDataIndex()
	{
		return DataIndex;
	}

	public string GetName()
	{
		if (GetNameFunc == null)
		{
			return string.Empty;
		}
		return GetNameFunc(DataIndex);
	}

	public string GetDesc()
	{
		if (GetDescFunc == null)
		{
			return string.Empty;
		}
		return GetDescFunc(DataIndex);
	}

	public bool GetLockState()
	{
		if (GetLockStateFunc == null)
		{
			return false;
		}
		return GetLockStateFunc(DataIndex);
	}

	public int GetInstanceDungeonId()
	{
		if (GetInstanceDungeonIdFunc == null)
		{
			return 0;
		}
		return GetInstanceDungeonIdFunc(DataIndex);
	}

	public string GetUnlockDesc()
	{
		if (GetUnlockDescFunc == null)
		{
			return string.Empty;
		}
		return GetUnlockDescFunc(DataIndex);
	}

	public int GetRecommendLevel()
	{
		if (GetRecommendLevelFunc == null)
		{
			return 0;
		}
		return GetRecommendLevelFunc(DataIndex);
	}

	public bool GetFinishState()
	{
		if (GetFinishStateFunc == null)
		{
			return false;
		}
		return GetFinishStateFunc(DataIndex);
	}

	public bool GetRedDotState()
	{
		if (GetRedDotStateFunc == null)
		{
			return false;
		}
		return GetRedDotStateFunc(DataIndex);
	}

	public Action<int>? GetClickCallBack()
	{
		return ClickCallBack;
	}

	public string GetSubTitle()
	{
		if (GetSubTitleFunc == null)
		{
			return string.Empty;
		}
		return GetSubTitleFunc(DataIndex);
	}

	public int GetDefaultDifficultIndex()
	{
		if (GetDefaultDifficultIndexFunc == null)
		{
			return 0;
		}
		return GetDefaultDifficultIndexFunc(DataIndex);
	}

	public string GetBgPath()
	{
		if (GetBgPathFunc == null)
		{
			return string.Empty;
		}
		return GetBgPathFunc(DataIndex);
	}

	public static ActivityEntranceSelectItemBaseData Create(int dataIndex, int uiLogicIndex, ActivityEntranceSelectItemSubData[]? subData, Func<int, string>? getNameFunc, Func<int, string>? getDescFunc, Func<int, string>? getSubTitleFunc, Func<int, bool>? getLockStateFunc, Func<int, int>? getInstanceDungeonIdFunc, Func<int, string>? getUnlockDescFunc, Func<int, bool>? getFinishStateFunc, Func<int, int>? getRecommendLevelFunc, Func<int, int>? getDefaultDifficultIndex, Func<int, string>? getBgPathFunc, Action<int>? clickCallBack, Func<int, bool>? getRedDotStateFunc)
	{
		return new ActivityEntranceSelectItemBaseData
		{
			SelectState = false,
			DataIndex = dataIndex,
			UiLogicIndex = uiLogicIndex,
			GetNameFunc = getNameFunc,
			GetDescFunc = getDescFunc,
			GetSubTitleFunc = getSubTitleFunc,
			GetLockStateFunc = getLockStateFunc,
			GetInstanceDungeonIdFunc = getInstanceDungeonIdFunc,
			GetUnlockDescFunc = getUnlockDescFunc,
			GetFinishStateFunc = getFinishStateFunc,
			GetRedDotStateFunc = getRedDotStateFunc,
			GetDefaultDifficultIndexFunc = getDefaultDifficultIndex,
			GetRecommendLevelFunc = getRecommendLevelFunc,
			GetBgPathFunc = getBgPathFunc,
			ClickCallBack = clickCallBack,
			SubDataList = (subData ?? Array.Empty<ActivityEntranceSelectItemSubData>())
		};
	}
}
