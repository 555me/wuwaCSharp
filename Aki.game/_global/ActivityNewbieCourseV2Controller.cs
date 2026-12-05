using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

[Controller(0)]
public class ActivityNewbieCourseV2Controller : ActivityControllerBase
{
	private int DataId;

	private static ActivityNewbieCourseV2Controller? _Instance;

	public static ActivityNewbieCourseV2Controller Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, int, int, int, int, int, int>(EEventName.OnPlayerLevelChanged, OnPlayerLevelChanged);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, int, int, int, int, int, int>(EEventName.OnPlayerLevelChanged, OnPlayerLevelChanged);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28195, (Action<IMessage, CallbackStatus>)OnRewardNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28195);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_NewcomerSynesthesiaLevelMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewNewbieCourseV2();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		DataId = data.Id;
		return new ActivityNewbieCourseV2Data();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override bool OnClear()
	{
		DataId = 0;
		return true;
	}

	public void RequestRewards(IReadOnlyList<int> targetLevels, int? activityId = null)
	{
		int dataId = activityId ?? DataId;
		if (targetLevels == null || targetLevels.Count <= 0 || dataId == 0)
		{
			return;
		}
		NewbieCourseV2RewardRequest val = NewbieCourseV2RewardRequest.Create();
		val.ActivityId = dataId;
		foreach (int targetLevel in targetLevels)
		{
			val.Level.Add(targetLevel);
		}
		Net.Instance.Call((ERequestMessageId)27099, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Invalid comparison between Unknown and I4
			NewbieCourseV2RewardResponse val2 = (NewbieCourseV2RewardResponse)msg;
			if (val2 != null)
			{
				ErrorCode errorCode = val2.ErrorCode;
				if ((int)errorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(errorCode, 16170);
				}
				else if (ActivityModel.Instance.GetActivityById(dataId) is ActivityNewbieCourseV2Data activityNewbieCourseV2Data && (int)activityNewbieCourseV2Data.Type == 110)
				{
					foreach (int targetLevel2 in targetLevels)
					{
						activityNewbieCourseV2Data.AddReceivedData(targetLevel2);
					}
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, dataId);
				}
			}
		}), 0);
	}

	public void RequestReward(int targetLevel, int? activityId = null)
	{
		RequestRewards(new _003C_003Ez__ReadOnlySingleElementList<int>(targetLevel), activityId);
	}

	public void RequestAllClaimableRewards(int? activityId = null)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		int num = activityId ?? DataId;
		if (num == 0 || !(ActivityModel.Instance.GetActivityById(num) is ActivityNewbieCourseV2Data activityNewbieCourseV2Data) || (int)activityNewbieCourseV2Data.Type != 110)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (NewbieCourseV2 config in ActivityNewbieCourseV2Config.Instance.GetConfigList(num))
		{
			NewbieCourseV2 current = config;
			if (activityNewbieCourseV2Data.GetRewardState(current.TargetLevel) == ENewbieCourseV2ItemState.CanReceive)
			{
				list.Add(current.TargetLevel);
			}
		}
		RequestRewards(list, num);
	}

	private void OnPlayerLevelChanged(int lastLevel, int currentLevel, int currentExp, int lastExp, int addExp, int currentMaxExp, int lastMaxExp)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		if (DataId != 0)
		{
			ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(DataId);
			if (activityById != null && (int)activityById.Type == 110)
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, DataId);
			}
		}
	}

	private void OnRewardNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		NewbieCourseV2RewardNotify val = (NewbieCourseV2RewardNotify)msg;
		if (val.ActivityId == DataId && ActivityModel.Instance.GetActivityById(DataId) is ActivityNewbieCourseV2Data activityNewbieCourseV2Data && (int)activityNewbieCourseV2Data.Type == 110)
		{
			activityNewbieCourseV2Data.SetReceiveData((IReadOnlyList<int>)val.HadTakeReward);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, DataId);
		}
	}

	public static ActivityNewbieCourseV2Controller GetOrCreateInstance()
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
		_Instance = new ActivityNewbieCourseV2Controller();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityNewbieCourseV2Controller()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
