using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

[Controller(0)]
public class ActivityMotorGiftController : ActivityControllerBase
{
	private static ActivityMotorGiftController? _Instance;

	public static ActivityMotorGiftController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.MotorDiyFullOutlookUpdate, (Action)OnMotorOutlookUpdate);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.MotorDiyFullOutlookUpdate, (Action)OnMotorOutlookUpdate);
	}

	private void OnMotorOutlookUpdate()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)115);
		if (currentActivitiesByType == null || currentActivitiesByType.Count == 0)
		{
			return;
		}
		foreach (ActivityBaseData item in currentActivitiesByType)
		{
			EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, item.Id);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, item.Id);
		}
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityMotoSkinMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityMotorGiftSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityMotorGiftData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public static ActivityMotorGiftController GetOrCreateInstance()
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
		_Instance = new ActivityMotorGiftController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMotorGiftController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
