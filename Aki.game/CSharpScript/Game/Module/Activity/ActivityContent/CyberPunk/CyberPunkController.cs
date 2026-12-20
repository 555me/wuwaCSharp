using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

[Controller(0)]
public class CyberPunkController : ActivityControllerBase
{
	public int CurrentActivityId;

	private static CyberPunkController? _Instance;

	public static CyberPunkController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityGuideCyberpunk";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new CyberPunkSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		CurrentActivityId = data.Id;
		return new CyberPunkData();
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)20541, (Action<IMessage, CallbackStatus>)OnEdgeRunnerUpdate);
		Net.Instance.Register((ENotifyMessageId)26915, (Action<IMessage, CallbackStatus>)OnEdgeRunnerFunctionPreUnlock);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)20541);
		Net.Instance.UnRegister((ENotifyMessageId)26915);
	}

	private void OnEdgeRunnerUpdate(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		EdgeRunnerUpdateNotify val = (EdgeRunnerUpdateNotify)msg;
		CyberPunkData currentActivityDataStatic = GetCurrentActivityDataStatic();
		if (currentActivityDataStatic != null)
		{
			if (val.HasFunctionId)
			{
				currentActivityDataStatic.AddUnlockedFunctionId(val.FunctionId);
				EventSystem.Instance.Emit(EEventName.OnCyberPunkItemUnLock);
			}
			if (val.Task != null)
			{
				currentActivityDataStatic.RefreshSingleTaskData(val.Task);
			}
			EventSystem.Instance.Emit(EEventName.OnCyberPunkTaskRefresh);
		}
	}

	private void OnEdgeRunnerFunctionPreUnlock(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		EdgeRunnerPreUnlockAvailableNotify notify = (EdgeRunnerPreUnlockAvailableNotify)msg;
		GetCurrentActivityDataStatic()?.AddPreUnlockedQuestIds(notify);
	}

	public CyberPunkData? GetCurrentActivityDataStatic()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)100);
		if (currentActivitiesByType == null || currentActivitiesByType.Count == 0)
		{
			return null;
		}
		return currentActivitiesByType[0] as CyberPunkData;
	}

	public void RequestScoreReward(int scoreId, Action? callback = null)
	{
		EdgeRunnerScoreRewardRequest val = EdgeRunnerScoreRewardRequest.Create();
		val.ScoreId = scoreId;
		Net.Instance.Call((ERequestMessageId)19638, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			EdgeRunnerScoreRewardResponse val2 = (EdgeRunnerScoreRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 18694);
				}
				else
				{
					CyberPunkData currentActivityDataStatic = GetCurrentActivityDataStatic();
					if (currentActivityDataStatic != null)
					{
						currentActivityDataStatic.UpdateRewardScoreId(scoreId);
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, currentActivityDataStatic.Id);
						EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, currentActivityDataStatic.Id);
						EventSystem.Instance.Emit(EEventName.OnCyberPunkTaskRefresh);
					}
					List<int> list = currentActivityDataStatic?.GetClaimableTaskIds() ?? new List<int>();
					if (list.Count > 0)
					{
						RequestTaskReward(list.ToArray());
					}
					callback?.Invoke();
				}
			}
		}), 0);
	}

	public void RequestTaskReward(int[] taskIds, Action? callback = null)
	{
		EdgeRunnerTaskRewardRequest val = EdgeRunnerTaskRewardRequest.Create();
		val.TaskIds.AddRange((IEnumerable<int>)taskIds);
		CyberPunkData currentActivityDataStatic = GetCurrentActivityDataStatic();
		if (currentActivityDataStatic != null)
		{
			val.ActivityId = currentActivityDataStatic.Id;
		}
		Net.Instance.Call((ERequestMessageId)23034, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			EdgeRunnerTaskRewardResponse val2 = (EdgeRunnerTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 20629);
				}
				else
				{
					CyberPunkData currentActivityDataStatic2 = GetCurrentActivityDataStatic();
					if (currentActivityDataStatic2 != null)
					{
						int[] array = taskIds;
						foreach (int taskId in array)
						{
							currentActivityDataStatic2.MarkTaskAsClaimed(taskId);
						}
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, currentActivityDataStatic2.Id);
						EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, currentActivityDataStatic2.Id);
						EventSystem.Instance.Emit(EEventName.OnCyberPunkTaskRefresh);
					}
					callback?.Invoke();
				}
			}
		}), 0);
	}

	public void PreOpenStoryFunction(int functionId, Action? callback = null)
	{
		EdgeRunnerFunctionPreUnlockRequest val = EdgeRunnerFunctionPreUnlockRequest.Create();
		val.FuncId = functionId;
		Net.Instance.Call((ERequestMessageId)28840, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			EdgeRunnerFunctionPreUnlockResponse val2 = (EdgeRunnerFunctionPreUnlockResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 20156);
				}
				else
				{
					callback?.Invoke();
				}
			}
		}), 0);
	}

	public CyberPunkData? GetCurrentActivityData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)100);
		CyberPunkData result = null;
		if (currentActivitiesByType.Count > 0)
		{
			result = ListExtensions.GetValueOrDefault<ActivityBaseData>((IReadOnlyList<ActivityBaseData>)currentActivitiesByType, 0) as CyberPunkData;
		}
		return result;
	}

	public string GetTimeVisibleAndRemainTimeText()
	{
		CyberPunkData currentActivityData = GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return "";
		}
		var (flag, result, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(currentActivityData);
		if (!flag)
		{
			return "";
		}
		return result;
	}

	public static CyberPunkController GetOrCreateInstance()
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
		_Instance = new CyberPunkController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CyberPunkController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
