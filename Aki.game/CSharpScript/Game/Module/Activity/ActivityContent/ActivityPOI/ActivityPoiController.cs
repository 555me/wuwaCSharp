using System;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.ActivityPOI;

[Controller(0)]
public class ActivityPoiController : ActivityControllerBase
{
	private static ActivityPoiController? _Instance;

	public static ActivityPoiController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleGuideActivityById.GetConfig(data.Id, true);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			RoleGuideActivity valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.ClientPrefabType;
		}
		int? num2 = num;
		if (num2.HasValue && num2 == 1)
		{
			return "UiItem_Activity37POI";
		}
		return "UiItem_ActivityRoleGuide";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleGuideActivityById.GetConfig(data.Id, true);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			RoleGuideActivity valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.ClientPrefabType;
		}
		int? num2 = num;
		if (num2.HasValue && num2 == 1)
		{
			return new ActivityPoiSubView();
		}
		return new ActivitySubViewRoleGuide();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleGuideActivityById.GetConfig(data.Id, true);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			RoleGuideActivity valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.ClientPrefabType;
		}
		int? num2 = num;
		if (num2.HasValue && num2 == 1)
		{
			return new ActivityPoiData();
		}
		return new ActivityRoleGuideData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public static ActivityPoiController GetOrCreateInstance()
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
		_Instance = new ActivityPoiController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityPoiController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
