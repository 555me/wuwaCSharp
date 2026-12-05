using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class ActivityCorniceMeetingController : ActivityControllerBase
{
	public int ActivityId;

	private static ActivityCorniceMeetingController? _Instance;

	public static ActivityCorniceMeetingController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_AbnormalData";
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)18364, (Action<IMessage, CallbackStatus>)OnChallengeEndNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)18364);
	}

	private void OnChallengeEndNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		CorniceChallengeEndNotify val = (CorniceChallengeEndNotify)msg;
		ActivityCorniceMeetingData currentActivityData = GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		ActivityCorniceMeetingLevelEntryData levelEntryData = currentActivityData.GetLevelEntryData(val.LevelPlayId);
		if (levelEntryData != null)
		{
			if (val.NewScoreRecord)
			{
				levelEntryData.MaxScore = val.Score;
			}
			levelEntryData.CurrentScore = val.Score;
			if (val.NewRemainingTimeRecord)
			{
				levelEntryData.RemainTime = val.RemainingTime;
			}
			EventSystem.Instance.Emit(EEventName.RefreshCorniceMeetingRedDot, val.LevelPlayId);
			EventSystem instance = EventSystem.Instance;
			CorniceChallenge value = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeConfig(val.LevelPlayId).Value;
			instance.Emit(EEventName.RefreshCommonActivityRedDot, value.ActivityId);
			UiManager.Instance.OpenView(EUiViewName.CorniceMeetingSettleView, val);
		}
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewCorniceMeeting();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new ActivityCorniceMeetingData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public ActivityCorniceMeetingData? GetCurrentActivityData()
	{
		return ActivityModel.Instance.GetActivityById(ActivityId) as ActivityCorniceMeetingData;
	}

	public void MultiCorniceMeetingRewardRequest(int activityId, Dictionary<int, List<int>> scoreList, Action callback)
	{
		MulCorniceMeetingRewardRequest val = MulCorniceMeetingRewardRequest.Create();
		val.ActivityId = activityId;
		foreach (KeyValuePair<int, List<int>> score in scoreList)
		{
			int key = score.Key;
			List<int> value = score.Value;
			CorniceMeetingRewardScoreList val2 = CorniceMeetingRewardScoreList.Create();
			val2.ScoreIndexes.AddRange((IEnumerable<int>)value);
			val.CorniceMeetingRewardScoreLists[key] = val2;
		}
		Net.Instance.Call((ERequestMessageId)20556, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			MulCorniceMeetingRewardResponse val3 = (MulCorniceMeetingRewardResponse)msg;
			if (val3 != null && (int)val3.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 20556);
			}
			else
			{
				ActivityCorniceMeetingData currentActivityData = GetCurrentActivityData();
				foreach (KeyValuePair<int, List<int>> score2 in scoreList)
				{
					int key2 = score2.Key;
					foreach (int item in score2.Value)
					{
						currentActivityData.UpdateRewarded(key2, item);
					}
					EventSystem.Instance.Emit(EEventName.RefreshCorniceMeetingRedDot, key2);
				}
				callback?.Invoke();
			}
		}), 0);
	}

	public void CorniceMeetingChallengeTransRequest(int levelPlayId)
	{
		CorniceChallengeTransRequest val = CorniceChallengeTransRequest.Create();
		val.LevelPlayId = levelPlayId;
		Net.Instance.Call((ERequestMessageId)23951, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Invalid comparison between Unknown and I4
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			CorniceChallengeTransResponse val2 = (CorniceChallengeTransResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0 && (int)val2.ErrorCode != 300196)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23951);
			}
		}), 0);
	}

	public static ActivityCorniceMeetingController GetOrCreateInstance()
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
		_Instance = new ActivityCorniceMeetingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityCorniceMeetingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
