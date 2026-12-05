using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;
using Google.Protobuf.Collections;

public class CumulativeShopController : ActivityControllerBase
{
	public int ActivityId;

	private static CumulativeShopController? _Instance;

	public static CumulativeShopController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiView_CumulativeShop";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new CumulativeShopSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new CumulativeShopData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)22181, (Action<IMessage, CallbackStatus>)ConsumptiveTaskInfoNotify);
		Net.Instance.Register((ENotifyMessageId)22825, (Action<IMessage, CallbackStatus>)ConsumptiveTotalScoreNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)22181);
		Net.Instance.UnRegister((ENotifyMessageId)22825);
	}

	public void ConsumptiveRewardRequest(int taskTab)
	{
		CumulativeShopData cumulativeShopData = GetCumulativeShopData();
		if (cumulativeShopData == null || !cumulativeShopData.TaskTabMap.TryGetValue(taskTab, out List<int> value) || value == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int item in value)
		{
			if (cumulativeShopData.TaskDataMap.TryGetValue(item, out ConsumptiveTaskInfo value2) && ((value2.Reward != null && value2.Reward.WaitReward != 0) ? 1 : 0) > (false ? 1 : 0))
			{
				list.Add(item);
			}
		}
		ConsumptiveRewardRequest val = ConsumptiveRewardRequest.Create();
		val.ActivityId = ActivityId;
		foreach (int item2 in list)
		{
			val.TaskIds.Add(item2);
		}
		Net.Instance.Call((ERequestMessageId)26335, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			ConsumptiveRewardResponse val2 = (ConsumptiveRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25276);
				}
				else
				{
					CumulativeShopData cumulativeShopData2 = GetCumulativeShopData();
					for (int i = 0; i < val2.TaskInfos.Count; i++)
					{
						ConsumptiveTaskInfo val3 = val2.TaskInfos[i];
						cumulativeShopData2.TaskDataMap[val3.Id] = val3;
						ConsumptiveTask value3 = CumulativeShopConfig.Instance.GetCumulativeShopTaskConfig(val3.Id).Value;
						int taskTab2 = value3.TaskTab;
						if (!cumulativeShopData2.TaskTabMap.TryGetValue(taskTab2, out List<int> value4) || value4 == null)
						{
							value4 = new List<int>();
						}
						if (!value4.Contains(val3.Id))
						{
							value4.Add(val3.Id);
						}
						cumulativeShopData2.TaskTabMap[taskTab2] = value4;
						EventSystem.Instance.Emit(EEventName.CumulativeShopTaskRefresh, taskTab2);
					}
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
				}
			}
		}), 0);
	}

	public CumulativeShopData GetCumulativeShopData()
	{
		return ActivityModel.Instance.GetActivityById(ActivityId) as CumulativeShopData;
	}

	public void ConsumptiveTaskInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		ConsumptiveTaskInfoNotify val = (ConsumptiveTaskInfoNotify)msg;
		CumulativeShopData cumulativeShopData = GetCumulativeShopData();
		cumulativeShopData.TaskDataMap[val.ConsumptiveTaskInfo.Id] = val.ConsumptiveTaskInfo;
		ConsumptiveTask value = CumulativeShopConfig.Instance.GetCumulativeShopTaskConfig(val.ConsumptiveTaskInfo.Id).Value;
		int taskTab = value.TaskTab;
		if (!cumulativeShopData.TaskTabMap.TryGetValue(taskTab, out List<int> value2) || value2 == null)
		{
			value2 = new List<int>();
		}
		if (!value2.Contains(val.ConsumptiveTaskInfo.Id))
		{
			value2.Add(val.ConsumptiveTaskInfo.Id);
		}
		cumulativeShopData.TaskTabMap[taskTab] = value2;
		EventSystem.Instance.Emit(EEventName.CumulativeShopTaskRefresh, taskTab);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
	}

	private void ConsumptiveTotalScoreNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ConsumptiveTotalScoreNotify val = (ConsumptiveTotalScoreNotify)msg;
		CumulativeShopData cumulativeShopData = GetCumulativeShopData();
		if (cumulativeShopData != null)
		{
			cumulativeShopData.TotalScore = val.TotalScore;
			EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, ActivityId);
		}
	}

	public void ConsumptiveActivityInfoRequest()
	{
		ConsumptiveActivityInfoRequest val = ConsumptiveActivityInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)24785, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			ConsumptiveActivityInfoResponse val2 = (ConsumptiveActivityInfoResponse)msg;
			CumulativeShopData cumulativeShopData = GetCumulativeShopData();
			cumulativeShopData.TaskDataMap.Clear();
			cumulativeShopData.TaskTabMap.Clear();
			RepeatedField<ConsumptiveTaskInfo> tasks = val2.ConsumptiveActivityInfo.Tasks;
			int totalScore = val2.ConsumptiveActivityInfo.TotalScore;
			cumulativeShopData.TotalScore = totalScore;
			foreach (ConsumptiveTaskInfo item in tasks)
			{
				cumulativeShopData.TaskDataMap[item.Id] = item;
				ConsumptiveTask value = CumulativeShopConfig.Instance.GetCumulativeShopTaskConfig(item.Id).Value;
				int taskTab = value.TaskTab;
				if (!cumulativeShopData.TaskTabMap.TryGetValue(taskTab, out List<int> value2) || value2 == null)
				{
					value2 = new List<int>();
				}
				value2.Add(item.Id);
				cumulativeShopData.TaskTabMap[taskTab] = value2;
			}
			EventSystem.Instance.Emit(EEventName.CumulativeShopTaskViewDataRefresh);
		}), 0);
	}

	public void ConsumptiveActivityScoreRequest()
	{
		CumulativeShopData data = GetCumulativeShopData();
		if (data == null || data.ScoreRequesting)
		{
			return;
		}
		data.ScoreRequesting = true;
		ConsumptiveActivityScoreRequest val = ConsumptiveActivityScoreRequest.Create();
		val.ActivityId = ActivityId;
		Net.Instance.Call((ERequestMessageId)21065, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			ConsumptiveActivityScoreResponse val2 = (ConsumptiveActivityScoreResponse)msg;
			data.ScoreRequesting = false;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15654);
				}
				else
				{
					data.TotalScore = val2.TotalScore;
					EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, ActivityId);
				}
			}
		}), 0);
	}

	public static CumulativeShopController GetOrCreateInstance()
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
		_Instance = new CumulativeShopController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CumulativeShopController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
