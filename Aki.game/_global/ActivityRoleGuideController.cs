using System;
using Aki.Protocol;

[Controller(0)]
public class ActivityRoleGuideController : ActivityControllerBase
{
	public int CurrentActivityId;

	private static ActivityRoleGuideController? _Instance;

	public static ActivityRoleGuideController Instance => _Instance;

	protected override void OnAddEvents()
	{
	}

	protected override void OnRemoveEvents()
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityRoleGuide";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewRoleGuide();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		CurrentActivityId = data.Id;
		return new ActivityRoleGuideData();
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public static ActivityRoleGuideController GetOrCreateInstance()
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
		_Instance = new ActivityRoleGuideController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRoleGuideController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
