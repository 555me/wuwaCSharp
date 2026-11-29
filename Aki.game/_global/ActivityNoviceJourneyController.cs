using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

[Controller(0)]
public class ActivityNoviceJourneyController : ActivityControllerBase
{
	private int DataId;

	private static ActivityNoviceJourneyController? _Instance;

	public static ActivityNoviceJourneyController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int, int, int, int, int, int>(EEventName.OnPlayerLevelChanged, OnPlayerLevelChanged);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int, int, int, int, int, int>(EEventName.OnPlayerLevelChanged, OnPlayerLevelChanged);
	}

	private void OnPlayerLevelChanged(int i, int i1, int arg3, int arg4, int arg5, int arg6, int arg7)
	{
		if (DataId != 0)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, DataId);
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24115, (Action<IMessage, CallbackStatus>)OnNewBieCourseRewardNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24115);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityRoleLevel";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewNoviceJourney();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		DataId = data.Id;
		return new ActivityNoviceJourneyData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	private void OnNewBieCourseRewardNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NewBieCourseRewardNotify val = (NewBieCourseRewardNotify)msg;
		(ActivityModel.Instance.GetActivityById(DataId) as ActivityNoviceJourneyData)?.SetReceiveData((IReadOnlyList<int>)val.HadTakeReward);
	}

	public void RequestReward(int level)
	{
		NewBieCourseRewardRequest val = NewBieCourseRewardRequest.Create();
		val.Level = level;
		Net.Instance.Call((ERequestMessageId)28784, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			NewBieCourseRewardResponse val2 = (NewBieCourseRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26083);
			}
			else
			{
				(ActivityModel.Instance.GetActivityById(DataId) as ActivityNoviceJourneyData)?.AddReceivedData(level);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, DataId);
			}
		}), 0);
	}

	public static ActivityNoviceJourneyController GetOrCreateInstance()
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
		_Instance = new ActivityNoviceJourneyController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityNoviceJourneyController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
