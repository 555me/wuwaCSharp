using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;

[Controller(0)]
public class ActivityRogueController : ActivityControllerBase
{
	public int ActivityId;

	public Dictionary<EUiViewName, Action<string[]?>> OpenViewFuncMap = new Dictionary<EUiViewName, Action<string[]>>();

	private static ActivityRogueController? _Instance;

	public static ActivityRogueController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		if (GetFunctionTypeById(data.Id) == ERogueFunctionType.View)
		{
			ActivityFunctionExecute(data.Id);
		}
	}

	private ERogueFunctionType? GetFunctionTypeById(int activityId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityRogueConfig.Instance?.GetActivityUniversalConfig(activityId);
		if (!val.HasValue)
		{
			return null;
		}
		RogueActivity value = val.Value;
		return (ERogueFunctionType)value.FunctionType;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityRogueConfig.Instance?.GetActivityUniversalConfig(data.Id);
		if (!val.HasValue)
		{
			return "UiItem_ActivityRouge";
		}
		RogueActivity value = val.Value;
		return value.ActivityResource;
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewRogue();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new ActivityRogueData();
	}

	protected override bool OnInit()
	{
		RegisterOpenViewFunc();
		return true;
	}

	protected override bool OnClear()
	{
		OpenViewFuncMap.Clear();
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason _)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		foreach (ActivityBaseData item in ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)6))
		{
			if (item is ActivityRogueData activityRogueData)
			{
				activityRogueData.OnQuestStateChange(questId, state);
			}
		}
	}

	public ActivityRogueData? GetCurrentActivityData()
	{
		if (!(ActivityModel.Instance.GetActivityById(ActivityId) is ActivityRogueData result))
		{
			return null;
		}
		return result;
	}

	public void RefreshActivityRedDot()
	{
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
	}

	public void ActivityFunctionExecute(int activityId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityRogueConfig.Instance?.GetActivityUniversalConfig(activityId);
		if (!val.HasValue)
		{
			return;
		}
		RogueActivity value = val.Value;
		string[] array = value.FunctionParams();
		List<string> list = ((array != null) ? new List<string>(array) : new List<string>());
		value = val.Value;
		switch ((ERogueFunctionType)value.FunctionType)
		{
		case ERogueFunctionType.Quest:
		{
			int? questId = null;
			if (list != null && list.Count >= 1)
			{
				questId = int.Parse(list[0]);
			}
			FunctionExecuteQuest(questId);
			break;
		}
		case ERogueFunctionType.View:
			if (list.Count >= 1)
			{
				EUiViewName viewName = (EUiViewName)list[0];
				List<string> params_ = ((list.Count > 1) ? list.GetRange(1, list.Count - 1) : new List<string>());
				FunctionExecuteView(viewName, params_);
			}
			break;
		case ERogueFunctionType.None:
			break;
		}
	}

	private void FunctionExecuteQuest(int? questId)
	{
		UiManager.Instance.OpenView(EUiViewName.QuestView, questId);
	}

	private void FunctionExecuteView(EUiViewName viewName, List<string>? params_)
	{
		if (OpenViewFuncMap.TryGetValue(viewName, out Action<string[]> value))
		{
			value((params_ != null && params_.Count > 0) ? params_.ToArray() : null);
		}
		else
		{
			UiManager.Instance.OpenView(viewName, params_?.ToArray());
		}
	}

	private void RegisterOpenViewFunc()
	{
		OpenViewFuncMap[EUiViewName.WorldMapView] = OpenWorldMapView;
		OpenViewFuncMap[EUiViewName.RoguelikeActivityView] = OpenRoguelikeActivityView;
	}

	private void OpenWorldMapView(string[]? params_)
	{
		int? num = ((params_ != null && params_.Length >= 1) ? new int?(int.Parse(params_[0])) : ((int?)null));
		if (num.HasValue && !MapModel.Instance.IsConfigMarkIdUnlock(num.Value))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
			return;
		}
		WorldMapViewOpenParams data = new WorldMapViewOpenParams
		{
			MarkId = ((params_ != null && params_.Length >= 1) ? new int?(int.Parse(params_[0])) : ((int?)null)),
			MarkType = EMarkType.None,
			OpenFogId = 0
		};
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
	}

	private void OpenRoguelikeActivityView(string[]? params_)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(RoguelikeController.Instance.OpenRoguelikeActivityView());
	}

	public static ActivityRogueController GetOrCreateInstance()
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
		_Instance = new ActivityRogueController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRogueController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
