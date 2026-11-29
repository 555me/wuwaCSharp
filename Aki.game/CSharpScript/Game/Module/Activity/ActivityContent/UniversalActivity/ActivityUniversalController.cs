using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.UniversalActivity;

[Controller(0)]
public class ActivityUniversalController : ActivityControllerBase
{
	public HashSet<int> UniversalActivityIdSet = new HashSet<int>();

	public Dictionary<EUiViewName, Action<string[]?>> OpenViewFuncMap = new Dictionary<EUiViewName, Action<string[]>>();

	private static ActivityUniversalController? _Instance;

	public static ActivityUniversalController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		if (GetFunctionTypeById(data.Id) == EActivityFunctionType.View)
		{
			ActivityFunctionExecute(data.Id);
		}
	}

	private EActivityFunctionType? GetFunctionTypeById(int activityId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityUniversalConfig = ActivityUniversalConfig.Instance.GetActivityUniversalConfig(activityId);
		if (!activityUniversalConfig.HasValue)
		{
			return null;
		}
		UniversalActivity value = activityUniversalConfig.Value;
		return (EActivityFunctionType)value.FunctionType;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityUniversalConfig = ActivityUniversalConfig.Instance.GetActivityUniversalConfig(data.Id);
		if (!activityUniversalConfig.HasValue)
		{
			return "";
		}
		UniversalActivity value = activityUniversalConfig.Value;
		return value.UiResource;
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewUniversal();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		UniversalActivityIdSet.Add(data.Id);
		return new ActivityUniversalData();
	}

	protected override bool OnInit()
	{
		RegisterOpenViewFunc();
		return true;
	}

	protected override bool OnClear()
	{
		UniversalActivityIdSet.Clear();
		OpenViewFuncMap.Clear();
		return true;
	}

	public void ActivityFunctionExecute(int activityId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityUniversalConfig = ActivityUniversalConfig.Instance.GetActivityUniversalConfig(activityId);
		if (!activityUniversalConfig.HasValue)
		{
			return;
		}
		UniversalActivity value = activityUniversalConfig.Value;
		string[] array = value.FunctionParams();
		switch ((EActivityFunctionType)value.FunctionType)
		{
		case EActivityFunctionType.Quest:
		{
			int? questId = null;
			if (array != null && array.Length >= 1)
			{
				questId = int.Parse(array[0]);
			}
			FunctionExecuteQuest(questId);
			break;
		}
		case EActivityFunctionType.View:
			if (array.Length >= 1)
			{
				EUiViewName viewName = (EUiViewName)array[0];
				string[] array2 = new string[array.Length - 1];
				Array.Copy(array, 1, array2, 0, array2.Length);
				FunctionExecuteView(viewName, array2);
			}
			break;
		case EActivityFunctionType.None:
			break;
		}
	}

	private void FunctionExecuteQuest(int? questId = null)
	{
		UiManager.Instance.OpenView(EUiViewName.QuestView, questId);
	}

	private void FunctionExecuteView(EUiViewName viewName, string[]? params_ = null)
	{
		if (OpenViewFuncMap.TryGetValue(viewName, out Action<string[]> value))
		{
			value(params_);
		}
		else
		{
			UiManager.Instance.OpenView(viewName, params_);
		}
	}

	private void RegisterOpenViewFunc()
	{
		OpenViewFuncMap.Add(EUiViewName.WorldMapView, OpenWorldMapView);
		OpenViewFuncMap.Add(EUiViewName.RoguelikeActivityView, OpenRoguelikeActivityView);
	}

	private void OpenWorldMapView(string[]? params_)
	{
		int? num = ((params_ != null) ? new int?(int.Parse(params_[0])) : ((int?)null));
		if (num.HasValue && !MapModel.Instance.IsConfigMarkIdUnlock(num.Value))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
			return;
		}
		WorldMapViewOpenParams data = new WorldMapViewOpenParams
		{
			MarkId = ((params_ != null) ? new int?(int.Parse(params_[0])) : ((int?)null)),
			MarkType = EMarkType.None,
			OpenFogId = 0
		};
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
	}

	private void OpenRoguelikeActivityView(string[]? params_)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeController.Instance.OpenRoguelikeActivityView();
	}

	public static ActivityUniversalController GetOrCreateInstance()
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
		_Instance = new ActivityUniversalController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityUniversalController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
