using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ActivityShipTowerController : ActivityControllerBase
{
	public ActivityShipTowerData? Data;

	private static ActivityShipTowerController? _Instance;

	public static ActivityShipTowerController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityMowingTower2";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewShipTower();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		Data = new ActivityShipTowerData();
		return Data;
	}

	protected override void OnRegisterNetEvent()
	{
	}

	protected override void OnUnRegisterNetEvent()
	{
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OpenActivityViewShipTower, (Action)OpenMainView);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OpenActivityViewShipTower, (Action)OpenMainView);
	}

	private void OpenMainView()
	{
		ActivityController.Instance.OpenActivityById(Data?.Id ?? 0);
	}

	public static void RefreshActivityRedDot()
	{
		foreach (ActivityBaseData item in ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)39))
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, item.Id);
		}
	}

	public static ActivityShipTowerController GetOrCreateInstance()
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
		_Instance = new ActivityShipTowerController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityShipTowerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
