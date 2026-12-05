using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;

[Controller(0)]
public class ActivityPreWarmController : ActivityControllerBase
{
	public ActivityPreWarmData? Data;

	private static ActivityPreWarmController? _Instance;

	public static ActivityPreWarmController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		if (ActivityPreWarmModel.Instance.IsHasQuest(questId) && Data != null)
		{
			EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, Data.Id);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Data.Id);
		}
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		int? num = ActivityPreWarmModel.Instance?.GetProgressId();
		if (!num.HasValue)
		{
			Log.Instance.Error((ELogModule)296, (ELogAuthor)88, "找不到当前正在进行的id", default(ReadOnlySpan<(string, object)>));
			return UniTask.FromResult<bool>(false);
		}
		IActivityPreWarmParam param = new IActivityPreWarmParam
		{
			Id = num.Value,
			IsParsing = true,
			ActivityId = Data?.Id
		};
		UiManager.Instance.OpenView(viewName, param);
		Log.Instance.Info((ELogModule)296, (ELogAuthor)88, "打开预热活动界面（解析）", default(ReadOnlySpan<(string, object)>));
		return UniTask.FromResult<bool>(true);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_PreheatActivityMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewPreWarm();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		Data = new ActivityPreWarmData();
		return Data;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public static ActivityPreWarmController GetOrCreateInstance()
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
		_Instance = new ActivityPreWarmController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityPreWarmController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
