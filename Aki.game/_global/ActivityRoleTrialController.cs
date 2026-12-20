using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;
using CSharpScript.Game.Module.Activity.ActivityContent.RoleTrial;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class ActivityRoleTrialController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterRoleTrialDungeonDirectly_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		public int roleId;

		public int instanceId;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Expected Obj, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					RoleTrialEnterCtx roleTrialCtx = new RoleTrialEnterCtx
					{
						ActivityId = activityId,
						RoleId = roleId
					};
					InstanceDungeonModel.Instance.InstanceEnterContentText.RoleTrialCtx = roleTrialCtx;
					val = InstanceDungeonController.Instance.PrewarTeamFightRequest(instanceId, new List<int>()).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CEnterRoleTrialDungeonDirectly_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly Dictionary<int, TimerHandle?> RefreshTimerHandle = new Dictionary<int, TimerHandle>();

	public List<int> CurrentActivityIdList = new List<int>();

	private static ActivityRoleTrialController? _Instance;

	public static ActivityRoleTrialController Instance => _Instance;

	protected override bool OnClear()
	{
		ClearAllRefreshTimer();
		return base.OnClear();
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29846, (Action<IMessage, CallbackStatus>)OnRoleTrialSettleNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29846);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, OnRoleSystemChangeRole);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.CrossDayZone, (Action)OnCrossDayZone);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int>(EEventName.RoleSystemChangeRole, OnRoleSystemChangeRole);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.CrossDayZone, (Action)OnCrossDayZone);
	}

	private void OnRoleSystemChangeRole(int trialRoleId)
	{
		if (trialRoleId.Equals(0))
		{
			return;
		}
		foreach (int currentActivityId in CurrentActivityIdList)
		{
			if (ActivityModel.Instance.GetActivityById(currentActivityId) is ActivityRoleTrialData activityRoleTrialData && activityRoleTrialData.IsRolePreviewOn())
			{
				activityRoleTrialData.TrialToIdMap.TryGetValue(trialRoleId, out var value);
				if (value != 0)
				{
					activityRoleTrialData.CurrentRoleId = value;
				}
			}
		}
	}

	private void OnWorldDone()
	{
		foreach (int currentActivityId in CurrentActivityIdList)
		{
			if (ActivityModel.Instance.GetActivityById(currentActivityId) is ActivityRoleTrialData activityRoleTrialData && activityRoleTrialData.IsRoleInstanceOn() && !GameModeController.Instance.IsInInstance())
			{
				IReadOnlyList<EdgeRunnerTrial> trialRoleListByTrialActivityId = CyberPunkConfig.Instance.GetTrialRoleListByTrialActivityId(currentActivityId);
				if (trialRoleListByTrialActivityId == null || trialRoleListByTrialActivityId.Count <= 0)
				{
					ActivityController.Instance.OpenActivityById(currentActivityId);
					break;
				}
			}
		}
	}

	private void OnCrossDayZone()
	{
		foreach (int currentActivityId in CurrentActivityIdList)
		{
			if (ActivityModel.Instance.GetActivityById(currentActivityId) is ActivityRoleTrialData data)
			{
				TryRefreshIsNewMap(data);
			}
		}
	}

	public void TryRefreshIsNewMap(ActivityRoleTrialData data)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		ClearSingleRefreshTimer(data.Id);
		double serverTime = TimeUtil.Instance.GetServerTime();
		double nearestTime = double.MaxValue;
		foreach (Tuple<double, double> value in data.RoleBeginEndTimeMap.Values)
		{
			double item = value.Item1;
			double item2 = value.Item2;
			double num = 0.0;
			if (serverTime < item)
			{
				num = item;
			}
			else if (serverTime < item2)
			{
				num = item2;
			}
			if (Math.Floor(serverTime / (double)TimeUtil.Instance.OneDaySeconds) == Math.Floor(num / (double)TimeUtil.Instance.OneDaySeconds) && num < nearestTime)
			{
				nearestTime = num;
			}
		}
		if (nearestTime < 9.223372036854776E+18)
		{
			RefreshTimerHandle[data.Id] = TimerSystem.RealTimeInstance.Forever((TTimerAction)((float _) =>
			{
				OnTimerRefresh(data, nearestTime);
			}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		}
	}

	private void OnTimerRefresh(ActivityRoleTrialData data, double refreshTime)
	{
		if (TimeUtil.Instance.GetServerTime() >= refreshTime)
		{
			data.RefreshExData();
			data.RefreshIsNewMap();
			EventSystem.Instance.Emit(EEventName.OnTrialRoleDataChanged, data.Id);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, data.Id);
			ClearSingleRefreshTimer(data.Id);
			TryRefreshIsNewMap(data);
		}
	}

	private void ClearSingleRefreshTimer(int activityId)
	{
		if (RefreshTimerHandle.Count > 0 && RefreshTimerHandle.TryGetValue(activityId, out TimerHandle value) && value != null && TimerSystem.RealTimeInstance.Has(value))
		{
			value.Remove();
			RefreshTimerHandle.Remove(activityId);
		}
	}

	private void ClearAllRefreshTimer()
	{
		if (RefreshTimerHandle.Count <= 0)
		{
			return;
		}
		foreach (TimerHandle value in RefreshTimerHandle.Values)
		{
			if (value != null && TimerSystem.RealTimeInstance.Has(value))
			{
				value.Remove();
			}
		}
		RefreshTimerHandle.Clear();
	}

	public List<ActivityRoleTrialData> GetCurrentActivityDataList()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType(8);
		List<ActivityRoleTrialData> list = new List<ActivityRoleTrialData>(currentActivitiesByType.Count);
		foreach (ActivityBaseData item in currentActivitiesByType)
		{
			list.Add((ActivityRoleTrialData)item);
		}
		return list;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityRoleTrial";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewRoleTrial();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityRoleTrialData();
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	private void OnRoleTrialSettleNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RoleTrialSettleNotify val = (RoleTrialSettleNotify)msg;
		if ((int)val.ErrorCode > 0)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 29846);
			Action<int> onClickedCallback = (int num) =>
			{
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
			};
			RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
			{
				ButtonTextId = "ConfirmBox_250_ButtonText_0",
				DescriptionTextId = null,
				IsTimeDownCloseView = false,
				IsClickedCloseView = true,
				OnClickedCallback = onClickedCallback
			};
			ItemRewardController.Instance.OpenExploreRewardView(3014, isSuccess: false, null, null, null, new List<IRewardExploreConfirmButton> { item });
		}
	}

	public void RequestRoleInstanceReward(int roleId, int activityId)
	{
		TrialRoleRewardRequest val = TrialRoleRewardRequest.Create();
		val.RoleId = roleId;
		Net.Instance.Call((ERequestMessageId)20636, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			TrialRoleRewardResponse val2 = (TrialRoleRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20491);
				}
				if (ActivityModel.Instance.GetActivityById(activityId) is ActivityRoleTrialData activityRoleTrialData)
				{
					activityRoleTrialData.SetRewardStateByRoleId(roleId, ERoleTrialRewardState.FinishedAndClaimed);
					Log.Instance.Info((ELogModule)202, (ELogAuthor)38, "[角色试用活动]试用副本奖励领取成功", new ReadOnlySpan<(string, object)>(("RoleId", (object)roleId)));
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CEnterRoleTrialDungeonDirectly_003Ed__22))]
	public UniTask<bool> EnterRoleTrialDungeonDirectly(int instanceId, int activityId, int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterRoleTrialDungeonDirectly_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.instanceId = instanceId;
		obj.activityId = activityId;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterRoleTrialDungeonDirectly_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PushRoleIntroductionViewDone()
	{
		RoleTrialUiEndPush val = RoleTrialUiEndPush.Create();
		Net.Instance.Send((EPushMessageId)19728, (IMessage)(object)val);
	}

	public static ActivityRoleTrialController GetOrCreateInstance()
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
		_Instance = new ActivityRoleTrialController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRoleTrialController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
