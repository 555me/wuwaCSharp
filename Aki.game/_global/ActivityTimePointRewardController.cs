using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

[Controller(0)]
public class ActivityTimePointRewardController : ActivityControllerBase
{
	public const int TIME_AWARD_SEASON1_ACTIVITY_ID = 102000001;

	public const int TIME_AWARD_SEASON2_ACTIVITY_ID = 102000002;

	public const int TIME_AWARD_SEASON4_ACTIVITY_ID = 102000004;

	public const int TIME_AWARD_2026_SEASON2_ACTIVITY_ID = 102000005;

	public const int CHECK_IN_REWARD_ACTIVITY_ID = 102000009;

	private static ActivityTimePointRewardController? _Instance;

	public static ActivityTimePointRewardController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		if (data.Id == 102000001)
		{
			return "UiItem_ActivityTimePointReward";
		}
		if (data.Id == 102000002)
		{
			return "UiItem_WelfareInfoA";
		}
		if (data.Id == 102000004)
		{
			return "UiItem_WelfareBgC";
		}
		if (data.Id == 102000005)
		{
			return "UiItem_WelfareInfoB";
		}
		if (data.Id == 102000009)
		{
			return "UiItem_Welfare37";
		}
		return "UiItem_ActivityTimePointReward";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		if (data.Id == 102000001)
		{
			return new ActivitySubViewTimePointReward();
		}
		if (data.Id == 102000002)
		{
			return new CelebrationAwardSubView();
		}
		if (data.Id == 102000004)
		{
			return new MoonCelebrationAwardSubView();
		}
		if (data.Id == 102000005)
		{
			return new AnniversaryCelebrationAwardSubView();
		}
		if (data.Id == 102000009)
		{
			return new ActivitySubViewCheckInReward();
		}
		return new ActivitySubViewTimePointReward();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityTimePointRewardData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21826, (Action<IMessage, CallbackStatus>)OnTimePointRewardUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21826);
	}

	private void OnTimePointRewardUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TimePointRewardActivityConditionNotify val = (TimePointRewardActivityConditionNotify)msg;
		if (ActivityModel.Instance.GetActivityById(102000009) is ActivityTimePointRewardData activityTimePointRewardData)
		{
			activityTimePointRewardData.OnTimePointRewardUpdate(val.Data, 102000009);
			EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, activityTimePointRewardData.Id);
		}
	}

	public void GetRewardById(int activityId, int id)
	{
		TimePointActivityRewardRequest val = TimePointActivityRewardRequest.Create();
		val.Id = id;
		Net.Instance.Call((ERequestMessageId)25635, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			TimePointActivityRewardResponse val2 = (TimePointActivityRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18317);
			}
			else
			{
				(ActivityModel.Instance.GetActivityById(activityId) as ActivityTimePointRewardData).SetRewardToGotState(id);
			}
		}), 0);
	}

	public void GetBatchRewardById(int activityId, List<int> ids)
	{
		TimePointActivityBatchRewardRequest val = TimePointActivityBatchRewardRequest.Create();
		val.ActivityId = activityId;
		val.Ids.AddRange((IEnumerable<int>)ids);
		Net.Instance.Call((ERequestMessageId)28173, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			TimePointActivityBatchRewardResponse val2 = (TimePointActivityBatchRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18317);
				return;
			}
			ActivityTimePointRewardData activityTimePointRewardData = ActivityModel.Instance.GetActivityById(activityId) as ActivityTimePointRewardData;
			foreach (int id in ids)
			{
				activityTimePointRewardData.SetRewardToGotState(id);
			}
		}), 0);
	}

	public static ActivityTimePointRewardController GetOrCreateInstance()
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
		_Instance = new ActivityTimePointRewardController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityTimePointRewardController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
