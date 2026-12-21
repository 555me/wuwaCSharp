using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;
using Google.Protobuf;

[Controller(0)]
public class ActivityTurntableController : ActivityControllerBase
{
	private static ActivityTurntableController? _Instance;

	public static ActivityTurntableController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29792, (Action<IMessage, CallbackStatus>)OnTurntableTaskUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29792);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		if (data.GetPreGuideQuestFinishState())
		{
			return "UiItem_ActivityTurntable";
		}
		return "UiItem_ActivityTurntableLock";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		if (data.GetPreGuideQuestFinishState())
		{
			return new ActivitySubViewTurntable();
		}
		return new ActivitySubViewTurntableLock();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityTurntableData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		foreach (ActivityBaseData item in ActivityModel.Instance.GetCurrentActivitiesByType(15))
		{
			(item as ActivityTurntableData).OnQuestStateChange(questId, state, EQuestStatusUpdateReason.ReLogin);
		}
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		foreach (ActivityBaseData item in ActivityModel.Instance.GetCurrentActivitiesByType(15))
		{
			(item as ActivityTurntableData).OnCommonItemCountAnyChange(configId, count);
		}
	}

	private void OnTurntableTaskUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TurntableTaskUpdateNotify val = (TurntableTaskUpdateNotify)msg;
		foreach (ActivityBaseData item in ActivityModel.Instance.GetCurrentActivitiesByType(15))
		{
			ActivityTurntableData activityTurntableData = item as ActivityTurntableData;
			if (val.TurntableTask != null)
			{
				activityTurntableData.RefreshTask(val.TurntableTask, isInit: false);
			}
		}
	}

	public static void RequestTurntableRun(int activityId)
	{
		RunTurntableActivityRequest val = RunTurntableActivityRequest.Create();
		val.ActivityId = activityId;
		Net.Instance.Call((ERequestMessageId)25871, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RunTurntableActivityResponse val2 = (RunTurntableActivityResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24699);
				}
				if (ActivityModel.Instance.GetActivityById(activityId) is ActivityTurntableData activityTurntableData)
				{
					List<TItem> list = new List<TItem>();
					foreach (int key in val2.ItemMap.Keys)
					{
						TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), val2.ItemMap[key]);
						list.Add(item);
					}
					activityTurntableData.SetRunResult(val2.RewardId, list);
					EventSystem.Instance.Emit(EEventName.TurntableStartRun, val2.RewardId);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
				}
			}
		}), 0);
	}

	public static void ShowTurntableItemObtain(List<TItem> itemList, Action? onCloseCallback = null)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (itemList.Count == 0)
		{
			return;
		}
		List<RewardItemData> list = new List<RewardItemData>();
		foreach (TItem item2 in itemList)
		{
			RewardItemData item = new RewardItemData(item2.ItemData.ItemId, item2.Count, item2.ItemData.IncId);
			list.Add(item);
		}
		Nullable rewardViewFromSourceConfig = ItemRewardConfig.Instance.GetRewardViewFromSourceConfig(20531);
		int? num;
		if (!rewardViewFromSourceConfig.HasValue)
		{
			num = null;
		}
		else
		{
			RewardViewFromSource valueOrDefault = rewardViewFromSourceConfig.GetValueOrDefault();
			num = valueOrDefault.RewardViewId;
		}
		int? num2 = num;
		if (num2.HasValue)
		{
			ItemRewardController.Instance.OpenCommonRewardView(num2.Value, list, onCloseCallback);
		}
	}

	public static ActivityTurntableController GetOrCreateInstance()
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
		_Instance = new ActivityTurntableController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityTurntableController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
