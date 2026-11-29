using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

[Controller(0)]
public class ActivityMoraleController : ActivityControllerBase
{
	public ActivityMoraleData? Data;

	private static ActivityMoraleController? _Instance;

	public static ActivityMoraleController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		if (!data.GetPreGuideQuestFinishState())
		{
			int unFinishPreGuideQuestId = data.GetUnFinishPreGuideQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.MoraleAreaSumView);
		}
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_MoraleMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewMorale();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		Data = new ActivityMoraleData();
		return Data;
	}

	protected override void OnRegisterNetEvent()
	{
	}

	protected override void OnUnRegisterNetEvent()
	{
	}

	private ActivityMoraleController? GetController()
	{
		return ActivityManager.GetActivityController((ActivityType)54) as ActivityMoraleController;
	}

	public ActivityMoraleData? GetData()
	{
		return GetController()?.Data;
	}

	public void RefreshActivityRedDot()
	{
		int? num = GetData()?.Id;
		if (num.HasValue)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, num.Value);
		}
	}

	public static ActivityMoraleController GetOrCreateInstance()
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
		_Instance = new ActivityMoraleController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMoraleController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
