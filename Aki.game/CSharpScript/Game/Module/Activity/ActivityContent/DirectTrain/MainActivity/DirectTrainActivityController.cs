using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;

public class DirectTrainActivityController : ActivityControllerBase
{
	private static DirectTrainActivityController? _Instance;

	public static DirectTrainActivityController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new DirectTrainActivityData();
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new DirectTrainMainSubView();
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_PlotArriveGuide";
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public static DirectTrainActivityController GetOrCreateInstance()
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
		_Instance = new DirectTrainActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DirectTrainActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
