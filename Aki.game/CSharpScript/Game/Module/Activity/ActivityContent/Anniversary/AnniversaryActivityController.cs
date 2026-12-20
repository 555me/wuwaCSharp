using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

[Controller(0)]
public class AnniversaryActivityController : ActivityControllerBase
{
	private int ActivityId;

	private bool WorldDoneOnce;

	private readonly HashSet<int> SubActivityIds = new HashSet<int>();

	private bool HadCheckedOpenActivity;

	private static AnniversaryActivityController? _Instance;

	public static AnniversaryActivityController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiView_AnniversaryCelebrationMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new AnniversaryActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		CheckOpenActivity();
		return new AnniversaryActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)WorldDone);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityOpen, OnActivityOpenEvent);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)WorldDone);
		EventSystem.Instance.Remove(EEventName.OnActivityOpen, (Delegate)new Action<IReadOnlySet<int>>(OnActivityOpenEvent));
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	public void RequestThemePersonalScore(AnniversaryActivityData data)
	{
		List<int> rewardIds = data.GetPersonalCanReceiveRewardIds();
		if (rewardIds == null || rewardIds.Count == 0)
		{
			return;
		}
		ThemePersonalScoreRequest val = ThemePersonalScoreRequest.Create();
		foreach (int item in rewardIds)
		{
			val.Ids.Add(item);
		}
		Net.Instance.Call((ERequestMessageId)25280, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ThemePersonalScoreResponse val2 = (ThemePersonalScoreResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)27232);
				}
				else
				{
					data.UpdatePersonalRewardIds(rewardIds);
					EventSystem.Instance.Emit(EEventName.OnAnniversaryActivityRewardUpdate);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, data.Id);
				}
			}
		}), 0);
	}

	public void RequestThemeWorldScore(AnniversaryActivityData data)
	{
		List<int> rewardIds = data.GetWorldCanReceiveRewardIds();
		if (rewardIds == null || rewardIds.Count == 0)
		{
			return;
		}
		ThemeWorldScoreRequest val = ThemeWorldScoreRequest.Create();
		foreach (int item in rewardIds)
		{
			val.Ids.Add(item);
		}
		Net.Instance.Call((ERequestMessageId)22305, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ThemeWorldScoreResponse val2 = (ThemeWorldScoreResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)16665);
				}
				else
				{
					data.UpdateWorldRewardIds(rewardIds);
					EventSystem.Instance.Emit(EEventName.OnAnniversaryActivityRewardUpdate);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, data.Id);
				}
			}
		}), 0);
	}

	private void WorldDone()
	{
		WorldDoneOnce = true;
		CheckOpenActivity();
	}

	private void CacheSubActivityIds()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		SubActivityIds.Clear();
		IReadOnlyList<AnniversaryEntrance> anniversaryEntranceAll = AnniversaryActivityConfig.Instance.GetAnniversaryEntranceAll();
		if (anniversaryEntranceAll == null)
		{
			return;
		}
		foreach (AnniversaryEntrance item in anniversaryEntranceAll)
		{
			AnniversaryEntrance current = item;
			SubActivityIds.Add(current.ActivityId);
		}
	}

	private void OnActivityOpenEvent(IReadOnlySet<int> openActivities)
	{
		if (ActivityId == 0)
		{
			return;
		}
		if (SubActivityIds.Count == 0)
		{
			CacheSubActivityIds();
		}
		foreach (int openActivity in openActivities)
		{
			if (SubActivityIds.Contains(openActivity))
			{
				CheckOpenActivity(isInstantly: true);
				break;
			}
		}
	}

	private void OnRefreshCommonActivityRedDot(int uid)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		if (ActivityId != 0 && uid != ActivityId && ActivityModel.Instance.GetActivityById(ActivityId) is AnniversaryActivityData anniversaryActivityData && anniversaryActivityData.IsRelativeActivityId(uid))
		{
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
			}), 20f, (Stat)null, (string)null, true, 1f);
		}
	}

	public void SetCheckedOpenActivity(bool value)
	{
		HadCheckedOpenActivity = value;
	}

	public void CheckOpenActivity(bool isInstantly = false)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (PublicUtil.Instance.GetIsSilentLogin() || ActivityId == 0 || !WorldDoneOnce || GameModeController.Instance.IsInInstance() || HadCheckedOpenActivity)
		{
			return;
		}
		IReadOnlyList<AnniversaryEntrance> anniversaryEntranceAll = AnniversaryActivityConfig.Instance.GetAnniversaryEntranceAll();
		if (anniversaryEntranceAll == null)
		{
			return;
		}
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)38) as ServerStorageSet;
		bool flag = false;
		foreach (AnniversaryEntrance item in anniversaryEntranceAll)
		{
			AnniversaryEntrance current = item;
			if (ActivityModel.Instance.GetActivityById(current.ActivityId) != null && (serverStorageSet == null || !serverStorageSet.Has(current.ActivityId)))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		HadCheckedOpenActivity = true;
		SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.AnniversaryActivity, ESplashScreenType.Config, () =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected Obj, but got Unknown
			HadCheckedOpenActivity = false;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ActivityController.Instance.OpenActivityById(ActivityId);
			}), 100f, (Stat)null, (string)null, true, 1f);
		});
		SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask, isInstantly);
	}

	public static AnniversaryActivityController GetOrCreateInstance()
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
		_Instance = new AnniversaryActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AnniversaryActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
