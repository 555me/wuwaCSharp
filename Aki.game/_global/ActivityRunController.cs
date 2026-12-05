using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class ActivityRunController : ActivityControllerBase
{
	private static ActivityRunController? _Instance;

	public static ActivityRunController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return UiManager.Instance.IsViewOpen(EUiViewName.ActivityRunView);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityRunView, data);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_Running";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewRun();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityRun();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, IReadOnlyList<int>>(EEventName.OnReceiveActivityData, OnReceiveActivityData);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, IReadOnlyList<int>>(EEventName.OnReceiveActivityData, OnReceiveActivityData);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21077, (Action<IMessage, CallbackStatus>)OnParkourChallengeOpenNotify);
		Net.Instance.Register((ENotifyMessageId)21009, (Action<IMessage, CallbackStatus>)OnParkourChallengeEndNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21077);
		Net.Instance.UnRegister((ENotifyMessageId)21009);
	}

	public void SelectDefaultChallengeId(ActivityBaseData baseData)
	{
		int defaultOpenUiChallengeIndex = ActivityRunModel.Instance.GetDefaultOpenUiChallengeIndex(baseData);
		ActivityRunModel.Instance.SetStartViewSelectIndex(defaultOpenUiChallengeIndex);
	}

	private void RequestChallengeInfo()
	{
		ParkourChallengeRequest val = ParkourChallengeRequest.Create();
		Net.Instance.Call((ERequestMessageId)21481, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			ParkourChallengeResponse data = (ParkourChallengeResponse)msg;
			ActivityRunModel.Instance.OnReceiveMessageData(data);
		}), 0);
	}

	public void RequestTakeChallengeReward(int challengeId, int scoreIndex)
	{
		ParkourChallengeTakeRequest val = ParkourChallengeTakeRequest.Create();
		val.ChallengeId = challengeId;
		val.ScoreIndex = scoreIndex;
		Net.Instance.Call((ERequestMessageId)24399, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			ParkourChallengeTakeResponse val2 = (ParkourChallengeTakeResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21667);
			}
			else
			{
				ActivityRunModel.Instance.OnGetChallengeReward(challengeId, scoreIndex);
			}
		}), 0);
	}

	private void OnParkourChallengeOpenNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ParkourChallengeOpenNotify message = (ParkourChallengeOpenNotify)msg;
		ActivityRunModel.Instance.OnReceiveChallengeOpenNotify(message);
	}

	private void OnParkourChallengeEndNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ParkourChallengeEndNotify val = (ParkourChallengeEndNotify)msg;
		if (val.IsComplete)
		{
			ActivityRunData activityRunData = ActivityRunModel.Instance.GetActivityRunData(val.ChallengeId);
			if (activityRunData != null)
			{
				int miniTime = activityRunData.GetMiniTime();
				int maxScore = activityRunData.GetMaxScore();
				activityRunData.OnChallengeEnd(val);
				int miniTime2 = activityRunData.GetMiniTime();
				int maxScore2 = activityRunData.GetMaxScore();
				bool ifNewRecord = false;
				if (miniTime2 < miniTime || maxScore < maxScore2 || miniTime == 0)
				{
					ifNewRecord = true;
				}
				RunEndData runEndData = new RunEndData();
				runEndData.Phrase(val);
				runEndData.SetIfNewRecord(ifNewRecord);
				UiManager.Instance.OpenView(EUiViewName.ActivityRunSuccessView, runEndData);
			}
		}
		else
		{
			RunEndData runEndData2 = new RunEndData();
			runEndData2.Phrase(val);
			UiManager.Instance.OpenView(EUiViewName.ActivityRunFailView, runEndData2);
		}
	}

	public void RequestTransToParkourChallenge(int challengeId)
	{
		ParkourChallengeTransRequest val = ParkourChallengeTransRequest.Create();
		val.ChallengeId = challengeId;
		Net.Instance.Call((ERequestMessageId)27756, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			ParkourChallengeTransResponse val2 = (ParkourChallengeTransResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16542);
			}
			else
			{
				UiManager.Instance.CloseView(EUiViewName.ActivityRunSuccessView);
				UiManager.Instance.CloseView(EUiViewName.ActivityRunFailView);
			}
		}), 0);
	}

	private void OnReceiveActivityData(int type, IReadOnlyList<int> activityIds)
	{
		if (type == 0)
		{
			RequestChallengeInfo();
		}
	}

	public static ActivityRunController GetOrCreateInstance()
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
		_Instance = new ActivityRunController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRunController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
