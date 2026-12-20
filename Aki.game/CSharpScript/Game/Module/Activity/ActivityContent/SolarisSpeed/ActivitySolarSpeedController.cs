using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

[Controller(0)]
public class ActivitySolarSpeedController : ActivityControllerBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__21_0;

		internal void _003CHandleCloseInstanceEntrancePositively_003Eb__21_0(float _)
		{
			BlackScreenController.Instance.RemoveBlackScreen("Close", "SolarSpeed");
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestTeamParkourRewardRequest_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int uid;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Expected Obj, but got Unknown
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					TeamParkourRewardRequest val = TeamParkourRewardRequest.Create();
					val.ActivityId = SolarSpeedModel.Instance.CurrentActivityId;
					val.RewardId = uid;
					val2 = Net.Instance.CallAsync((ERequestMessageId)23703, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestTeamParkourRewardRequest_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				TeamParkourRewardResponse val3 = (TeamParkourRewardResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22240);
					result = false;
				}
				else
				{
					SolarSpeedModel.Instance.SyncAfterRewardedById(uid);
					EventSystem.Instance.Emit(EEventName.SolarSpeedRewarded);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, SolarSpeedModel.Instance.CurrentActivityId);
					result = true;
				}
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

	private static ActivitySolarSpeedController? _Instance;

	public static ActivitySolarSpeedController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, data.Id);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_GongduolaOnlineGuide";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySolarSpeedSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return SolarSpeedModel.Instance.ActivityData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)22433, (Action<IMessage, CallbackStatus>)HandleTeamParkourTaskNotify);
		Net.Instance.Register((ENotifyMessageId)29681, (Action<IMessage, CallbackStatus>)HandleTeamParkourSettleNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)22433);
		Net.Instance.UnRegister((ENotifyMessageId)29681);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.OnSelectInstanceIdChallenge, HandleOnSelectInstanceIdChallenge);
		EventSystem.Instance.Add<int>(EEventName.CloseInstanceEntrancePositively, HandleCloseInstanceEntrancePositively);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnSelectInstanceIdChallenge, (Delegate)new Action<int>(HandleOnSelectInstanceIdChallenge));
		EventSystem.Instance.Remove(EEventName.CloseInstanceEntrancePositively, (Delegate)new Action<int>(HandleCloseInstanceEntrancePositively));
	}

	public override bool GetActivityLevelUnlockState(int instanceId)
	{
		bool flag = !GameModeModel.Instance.IsMulti || PlayerInfoModel.Instance.GetId() == OnlineModel.Instance.OwnerId;
		return SolarSpeedModel.Instance.IsUnlockByInstanceId(instanceId) & flag;
	}

	[AsyncStateMachine(typeof(_003CRequestTeamParkourRewardRequest_003Ed__10))]
	public UniTask<bool> RequestTeamParkourRewardRequest(int uid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTeamParkourRewardRequest_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.uid = uid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTeamParkourRewardRequest_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SyncCurrentChosenLevelId(int id)
	{
		SolarSpeedModel.Instance.SetCurrentChosenTabInRewardView(id);
	}

	public void HandleConfirmClickInActivitySubView()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonEntranceController.Instance.EnterEntrance(9000);
	}

	public void HandleOnClickRewardInActivitySubView()
	{
		SolarSpeedModel instance = SolarSpeedModel.Instance;
		if (instance.ActivityData.IsUnLock())
		{
			UiManager.Instance.OpenView(EUiViewName.SolarSpeedRewardView, instance.BuildSolarSpeedRewardViewDataById(instance.DefaultLevelIdInRewardView));
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("LianjiPaoku_Reward_Cannot_Open_Tips");
		}
	}

	public void HandleClickPlayerInResultView(int playerId)
	{
		FriendController.Instance.RequestFriendApplyAddSend(playerId, (FriendApplyWay)1);
	}

	public void HandleClickNextInResultView()
	{
		SolarSpeedModel instance = SolarSpeedModel.Instance;
		RewardExploreConfirmButtonData item = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "LianjiPaoku_End_Leave",
			DescriptionTextId = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = true,
			OnClickedCallback = OnClickQuit
		};
		ItemRewardController.Instance.OpenExploreRewardView(3024, isSuccess: true, null, null, null, new List<IRewardExploreConfirmButton> { item }, null, null, null, null, null, null, null, instance.BuildSettleReachTargetData());
		static void OnClickQuit(int _)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon();
		}
	}

	public string? GetInstanceSubtitleTextIdByInstanceId(int instanceId)
	{
		return SolarSpeedModel.Instance.GetInstanceSubtitleTextIdByInstanceId(instanceId);
	}

	public string[]? GetInstanceSubtitleArgsByInstanceId(int instanceId)
	{
		return SolarSpeedModel.Instance.GetInstanceSubtitleArgsByInstanceId(instanceId);
	}

	private void HandleTeamParkourTaskNotify(IMessage? __msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TeamParkourTaskNotify msg = (TeamParkourTaskNotify)__msg;
		SolarSpeedModel.Instance.SyncTeamParkourTaskNotify(msg);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, SolarSpeedModel.Instance.CurrentActivityId);
	}

	private void HandleTeamParkourSettleNotify(IMessage? __msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TeamParkourSettleNotify val = (TeamParkourSettleNotify)__msg;
		foreach (PlayerSettleInfo playerSettleInfo in val.PlayerSettleInfos)
		{
			PlayerSettleInfo val2 = playerSettleInfo;
		}
		SolarSpeedModel instance = SolarSpeedModel.Instance;
		instance.SyncTeamParkourSettleNotify(val);
		UiManager.Instance.OpenView(EUiViewName.SolarSpeedResultView, instance.BuildSolarSpeedResultViewData());
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, instance.CurrentActivityId);
	}

	private void HandleOnSelectInstanceIdChallenge(int instanceId)
	{
		if (InstanceDungeonEntranceConfig.Instance.GetEntranceIdByInstanceId(instanceId) == 9000)
		{
			SolarSpeedModel instance = SolarSpeedModel.Instance;
			instance.SyncInstanceClicked(instanceId);
			EventSystem.Instance.Emit(EEventName.OnChallengeInstanceRedDot, instanceId);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, instance.CurrentActivityId);
		}
	}

	private void HandleCloseInstanceEntrancePositively(int entranceId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		if (entranceId != 9000)
		{
			return;
		}
		BlackScreenController.Instance.AddBlackScreen("Start", "SolarSpeed");
		TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
		TTimerAction val = _003C_003Ec._003C_003E9__21_0;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				BlackScreenController.Instance.RemoveBlackScreen("Close", "SolarSpeed");
			};
			_003C_003Ec._003C_003E9__21_0 = val2;
			val = val2;
		}
		gameplayTimeInstance.Delay(val, 300f, (Stat)null, (string)null, true, 1f);
	}

	public static ActivitySolarSpeedController GetOrCreateInstance()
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
		_Instance = new ActivitySolarSpeedController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivitySolarSpeedController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
