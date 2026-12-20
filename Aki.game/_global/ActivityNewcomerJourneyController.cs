using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class ActivityNewcomerJourneyController : ActivityControllerBase
{
	private const int NEWCOMER_SPLASH_CACHE_KEY = 1;

	private bool PendingSplashAfterActivitySync;

	private int ActivityId;

	private static ActivityNewcomerJourneyController? _Instance;

	public static ActivityNewcomerJourneyController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<int, IReadOnlyList<int>>(EEventName.OnReceiveActivityData, OnReceiveActivityData);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove<int, IReadOnlyList<int>>(EEventName.OnReceiveActivityData, OnReceiveActivityData);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)23781, (Action<IMessage, CallbackStatus>)OnNewbieAdventureTaskUpdateNotify);
	}

	private void OnReceiveActivityData(int type, IReadOnlyList<int> activityIds)
	{
		if (!PendingSplashAfterActivitySync || type != 2)
		{
			return;
		}
		if (PublicUtil.Instance.GetIsSilentLogin())
		{
			PendingSplashAfterActivitySync = false;
			return;
		}
		ActivitySevenDaySignData activitySevenDaySignData = TryGetSignInActivityData();
		if (activitySevenDaySignData != null)
		{
			TryPushNewcomerSplash(activitySevenDaySignData);
		}
	}

	private void OnWorldDone()
	{
		if (!PublicUtil.Instance.GetIsSilentLogin())
		{
			ActivitySevenDaySignData activitySevenDaySignData = TryGetSignInActivityData();
			if (activitySevenDaySignData == null)
			{
				PendingSplashAfterActivitySync = true;
			}
			else
			{
				TryPushNewcomerSplash(activitySevenDaySignData);
			}
		}
	}

	public ActivitySevenDaySignData? TryGetSignInActivityData()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		int type = 2;
		List<ActivityBaseData> activitiesByType = ActivityModel.Instance.GetActivitiesByType(type);
		if (activitiesByType == null || activitiesByType.Count <= 0)
		{
			return null;
		}
		ActivitySevenDaySignData activitySevenDaySignData = null;
		foreach (ActivityBaseData item in activitiesByType)
		{
			if (!(item is ActivitySevenDaySignData activitySevenDaySignData2))
			{
				continue;
			}
			Nullable activitySignById = ActivitySevenDaySignConfig.Instance.GetActivitySignById(activitySevenDaySignData2.Id);
			if (activitySignById.HasValue)
			{
				ActivitySign value = activitySignById.Value;
				if (value.Type == 3)
				{
					activitySevenDaySignData = activitySevenDaySignData2;
					break;
				}
			}
		}
		if (activitySevenDaySignData == null)
		{
			return null;
		}
		if (!activitySevenDaySignData.CheckIfInOpenTime())
		{
			return null;
		}
		return activitySevenDaySignData;
	}

	private void TryPushNewcomerSplash(ActivitySevenDaySignData data, bool isInstantly = false)
	{
		int activityId = data.Id;
		if (!HasShowedSplash(activityId))
		{
			SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.NewcomerActivity, ESplashScreenType.Config, () =>
			{
				UiManager.Instance.OpenView(EUiViewName.NewcomerSplashView, activityId);
				SaveShowSplash(activityId);
			});
			SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask, isInstantly);
		}
	}

	public bool HasShowedSplash(int activityId)
	{
		return ActivityModel.Instance.GetActivityCacheData(activityId, 0, 1, 0, 0) == 1;
	}

	public void SaveShowSplash(int activityId)
	{
		if (!HasShowedSplash(activityId))
		{
			ActivityModel.Instance.SaveActivityData(activityId, 1, 0, 0, 1);
		}
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)23781);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_NewcomerExperienceMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewNewcomerJourney();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new ActivityNewcomerJourneyData();
	}

	public ActivityNewcomerJourneyData GetNewcomerJourneyData()
	{
		return ActivityModel.Instance.GetActivityById(ActivityId) as ActivityNewcomerJourneyData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	private void OnNewbieAdventureTaskUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NewbieAdventureTaskUpdateNotify val = (NewbieAdventureTaskUpdateNotify)msg;
		(ActivityModel.Instance.GetActivityById(val.ActivityId) as ActivityNewcomerJourneyData).UpdateChapterData((IEnumerable<NewbieAdventureV2ChapterPb>)val.Chapter);
		EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, val.ActivityId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, val.ActivityId);
	}

	public void GetTaskReward(int activityId, List<int> taskIds)
	{
		NewbieAdventureTaskRewardRequest val = NewbieAdventureTaskRewardRequest.Create();
		val.ActivityId = activityId;
		val.TaskIds.AddRange((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)24686, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			NewbieAdventureTaskRewardResponse val2 = (NewbieAdventureTaskRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19690);
			}
		}), 0);
	}

	public void GetChapterReward(int activityId, int chapterId)
	{
		NewbieAdventureChapterDropRequest val = NewbieAdventureChapterDropRequest.Create();
		val.ActivityId = activityId;
		val.ChapterId = chapterId;
		Net.Instance.Call((ERequestMessageId)23786, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			NewbieAdventureChapterDropResponse val2 = (NewbieAdventureChapterDropResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28215);
			}
		}), 0);
	}

	public void GetSelectRole(int activityId, int chapterId, int roleId)
	{
		NewbieAdventureRoleRewardRequest val = NewbieAdventureRoleRewardRequest.Create();
		val.ActivityId = activityId;
		val.ChapterId = chapterId;
		val.RoleId = roleId;
		Net.Instance.Call((ERequestMessageId)20766, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			NewbieAdventureRoleRewardResponse val2 = (NewbieAdventureRoleRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15922);
			}
		}), 0);
	}

	public static ActivityNewcomerJourneyController GetOrCreateInstance()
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
		_Instance = new ActivityNewcomerJourneyController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityNewcomerJourneyController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
