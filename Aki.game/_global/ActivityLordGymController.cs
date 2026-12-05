using System;
using System.Collections.Generic;
using Aki.Protocol;

[Controller(0)]
public class ActivityLordGymController : ActivityControllerBase
{
	private static ActivityLordGymController? _Instance;

	public static ActivityLordGymController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_LordGym35Main";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new LordGymThird5ActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new LordGymActivityData();
	}

	public LordGymActivityData GetCurrentActivityData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)34);
		LordGymActivityData result = null;
		if (currentActivitiesByType != null)
		{
			foreach (ActivityBaseData item in currentActivitiesByType)
			{
				result = item as LordGymActivityData;
			}
		}
		return result;
	}

	public static ActivityLordGymController GetOrCreateInstance()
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
		_Instance = new ActivityLordGymController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityLordGymController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
