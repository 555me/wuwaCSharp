using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Giant.Activity;

[Controller(0)]
public class GiantActivityController : ActivityControllerBase
{
	private GiantActivityData? Data;

	private static GiantActivityController? _Instance;

	public static GiantActivityController Instance => _Instance;

	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (viewName != EUiViewName.GiantSystemMainView || Data == null)
		{
			return UniTask.FromResult<bool>(false);
		}
		OnOpenView(Data);
		return UniTask.FromResult<bool>(true);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		if (!data.GetPreGuideQuestFinishState())
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, data.GetUnFinishPreGuideQuestId());
			return;
		}
		EventSystem.Instance.Emit(EEventName.ChangeActivityViewNeedBlurState, p1: false);
		IGiantSystemMainOpenParam param = new GiantSystemMainOpenParam
		{
			ActivityId = data.Id
		};
		UiManager.Instance.OpenView(EUiViewName.GiantSystemMainView, param);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_GiantSystemEntrance";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new GiantActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		Data = new GiantActivityData();
		return Data;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public static GiantActivityController GetOrCreateInstance()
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
		_Instance = new GiantActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GiantActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
