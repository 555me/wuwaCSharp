using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.AdventureGuide;

[Controller(0)]
public class ActivityDoubleRewardController : ActivityControllerBase
{
	private readonly HashSet<int> UniversalActivityIdSet = new HashSet<int>();

	private static ActivityDoubleRewardController? _Instance;

	public static ActivityDoubleRewardController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return ((ActivityDoubleRewardData)data).Prefab;
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewDoubleReward();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		UniversalActivityIdSet.Add(data.Id);
		return new ActivityDoubleRewardData();
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		UniversalActivityIdSet.Clear();
		return true;
	}

	public bool IsAnyActivityHasLeftUpCount()
	{
		foreach (ActivityBaseData item in ActivityModel.Instance.GetActivitiesByType(7))
		{
			if (item.CheckIfInShowTime() && (item as ActivityDoubleRewardData).LeftUpCount > 0)
			{
				return true;
			}
		}
		return false;
	}

	public ActivityDoubleRewardData GetAdventureUpActivity(EDungeonType type)
	{
		foreach (int item in UniversalActivityIdSet)
		{
			if (ActivityModel.Instance.GetActivityById(item) is ActivityDoubleRewardData activityDoubleRewardData && activityDoubleRewardData.CheckIfInOpenTime() && Array.IndexOf(activityDoubleRewardData.AdventureGuideUpList, type) >= 0)
			{
				return activityDoubleRewardData;
			}
		}
		return null;
	}

	public ActivityDoubleRewardData? GetDungeonUpActivity(IList<int> customTypes, bool isInstance = true)
	{
		foreach (int item2 in UniversalActivityIdSet)
		{
			if (!(ActivityModel.Instance.GetActivityById(item2) is ActivityDoubleRewardData activityDoubleRewardData) || !activityDoubleRewardData.CheckIfInOpenTime())
			{
				continue;
			}
			int[] dungeonUpList = activityDoubleRewardData.GetDungeonUpList(isInstance);
			foreach (int item in dungeonUpList)
			{
				if (customTypes.Contains(item))
				{
					return activityDoubleRewardData;
				}
			}
		}
		return null;
	}

	public string GetDungeonUpActivityFullTip(List<int> customTypes, bool isInstance = true)
	{
		return GetDungeonUpActivity(customTypes, isInstance)?.GetFullTip();
	}

	public bool HasAnyDoubleRewardActivityShowing()
	{
		return ActivityModel.Instance.GetIsActivityShowingByType(7);
	}

	public static ActivityDoubleRewardController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ActivityDoubleRewardController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityDoubleRewardController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
