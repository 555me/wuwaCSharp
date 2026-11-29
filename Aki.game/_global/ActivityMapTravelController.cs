using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class ActivityMapTravelController : ActivityControllerBase
{
	private static ActivityMapTravelController? _Instance;

	public static ActivityMapTravelController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)18368, (Action<IMessage, CallbackStatus>)OnMapTravelInfoUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)18368);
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

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_TravelMapSubView";
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		ActivityMapTravelData mapTravelData = GetMapTravelData();
		if (mapTravelData != null && mapTravelData.PhantomQuestIds.Contains(questId))
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, mapTravelData.Id);
		}
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ActivityMapTravelData mapTravelData = GetMapTravelData();
		if (mapTravelData == null)
		{
			return;
		}
		MapTravelConfig activityConfig = mapTravelData.GetActivityConfig();
		if (activityConfig.ExpItemId == configId)
		{
			if (mapTravelData.CanTravelLevelUp())
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, mapTravelData.Id);
			}
			TryOpenLevelTipsView(mapTravelData);
		}
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewMapTravel();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityMapTravelData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public ActivityMapTravelData? GetMapTravelData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType(32);
		ActivityMapTravelData result = null;
		if (currentActivitiesByType.Count > 0)
		{
			result = currentActivitiesByType[0] as ActivityMapTravelData;
		}
		return result;
	}

	private void OnMapTravelInfoUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MapTravelInfoUpdateNotify val = (MapTravelInfoUpdateNotify)msg;
		ActivityMapTravelData mapTravelData = GetMapTravelData();
		if (mapTravelData != null)
		{
			if (val.ActivityTask != null)
			{
				mapTravelData.RefreshTravelTaskData(val.ActivityTask);
			}
			if (val.SoarLevel != null)
			{
				mapTravelData.RefreshSoarChallengePlayData(val.SoarLevel);
				GeneralLogicTreeModel.Instance.HistorySoarScore = val.SoarLevel.HistorySoarScore;
			}
			if (val.HasUnLockArea)
			{
				mapTravelData.UnlockAreaData(val.UnLockArea);
			}
			if (val.HasUnLockMonsterId)
			{
				mapTravelData.UnlockPhantom(val.UnLockMonsterId);
			}
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, mapTravelData.Id);
		}
	}

	public void RequestMapTravelLevelUp(Action<bool> callback = null)
	{
		MapTravelLevelUpRequest val = MapTravelLevelUpRequest.Create();
		Net.Instance.Call((ERequestMessageId)25529, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			MapTravelLevelUpResponse val2 = (MapTravelLevelUpResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29539);
				callback?.Invoke(obj: false);
			}
			else
			{
				ActivityMapTravelData mapTravelData = GetMapTravelData();
				if (mapTravelData == null)
				{
					callback?.Invoke(obj: false);
				}
				else
				{
					mapTravelData.TravelLevel++;
					callback?.Invoke(obj: true);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, mapTravelData.Id);
					TryOpenLevelTipsView(mapTravelData);
				}
			}
		}), 0);
	}

	public void RequestMultiMapTravelTaskReward(List<int> ids)
	{
		MulMapTravelTaskRewardRequest val = MulMapTravelTaskRewardRequest.Create();
		val.TaskId.AddRange((IEnumerable<int>)ids);
		Net.Instance.Call((ERequestMessageId)22135, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MulMapTravelTaskRewardResponse val2 = (MulMapTravelTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21153);
				}
				else
				{
					ActivityMapTravelData mapTravelData = GetMapTravelData();
					if (mapTravelData != null)
					{
						foreach (int id in ids)
						{
							mapTravelData.SetTravelTaskDataDone(id);
						}
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, mapTravelData.Id);
						EventSystem.Instance.Emit(EEventName.MapTravelTaskRefresh);
					}
				}
			}
		}), 0);
	}

	public void RequestTakeTaskFinalReward()
	{
		MapTravelFullRewardRequest val = MapTravelFullRewardRequest.Create();
		Net.Instance.Call((ERequestMessageId)25515, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MapTravelFullRewardResponse val2 = (MapTravelFullRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26703);
				}
				else
				{
					ActivityMapTravelData mapTravelData = GetMapTravelData();
					if (mapTravelData != null)
					{
						mapTravelData.TaskFinalRewardData.IsReceived = true;
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, mapTravelData.Id);
						EventSystem.Instance.Emit(EEventName.MapTravelTaskRefresh);
					}
				}
			}
		}), 0);
	}

	public void RequestMultiTakeSoarChallengeReward(List<int> rewardIds)
	{
		MulMapTravelSoarRewardRequest val = MulMapTravelSoarRewardRequest.Create();
		val.TaskIds.AddRange((IEnumerable<int>)rewardIds);
		Net.Instance.Call((ERequestMessageId)18713, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MulMapTravelSoarRewardResponse val2 = (MulMapTravelSoarRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22967);
				}
				else
				{
					ActivityMapTravelData mapTravelData = GetMapTravelData();
					if (mapTravelData != null)
					{
						foreach (int rewardId in rewardIds)
						{
							mapTravelData.SetSoarChallengeRewardDone(rewardId);
						}
						EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, mapTravelData.Id);
						EventSystem.Instance.Emit(EEventName.MapTravelSoarRefresh);
					}
				}
			}
		}), 0);
	}

	private void TryOpenLevelTipsView(ActivityMapTravelData data)
	{
		if (!UiManager.Instance.IsViewOpen(EUiViewName.TravelLevelTipsView))
		{
			UiManager.Instance.OpenView(EUiViewName.TravelLevelTipsView, data);
		}
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityUnlockTipMapTravelView);
	}

	public void OpenSoarStrengthView(float changeValue)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		float baseMax = FormationAttributeController.Instance.GetBaseMax(EFormationAttributeId.SoarStrength);
		Nullable config = ConfigFormationPropertyById.GetConfig(10, true);
		AttributeInfo attributeInfo = new AttributeInfo();
		FormationProperty value = config.Value;
		attributeInfo.Name = value.Name;
		value = config.Value;
		attributeInfo.IconPath = value.Icon;
		attributeInfo.ShowArrow = true;
		attributeInfo.PreText = Math.Floor((double)(baseMax - changeValue) / 100.0).ToString();
		attributeInfo.CurText = Math.Floor((double)baseMax / 100.0).ToString();
		AttributeInfo item = attributeInfo;
		LevelUpSuccessAttributeData data = new LevelUpSuccessAttributeData
		{
			Title = "Flying_EnergyUp",
			StrengthUpgradeData = new StrengthUpgradeData
			{
				AttributeId = EFormationAttributeId.SoarStrength,
				SingleStrengthValue = ConfigCommonParamById.GetIntConfig("FlySingleStrengthValue").Value,
				MaxSingleStrengthItemCount = ConfigCommonParamById.GetIntConfig("FlyMaxSingleStrengthItemCount").Value,
				MaxStrength = (int)baseMax
			},
			AttributeInfo = new List<IAttributeInfo> { item }
		};
		RoleLevelUpSuccessController.Instance.OpenSuccessAttributeView(data);
	}

	public static ActivityMapTravelController GetOrCreateInstance()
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
		_Instance = new ActivityMapTravelController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMapTravelController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
