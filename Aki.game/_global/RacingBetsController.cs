using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class RacingBetsController : ActivityControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRacingBetsMatchInfoRequestAsync_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int activityId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RacingBetsMatchInfoRequest val = RacingBetsMatchInfoRequest.Create();
					val.ActivityId = activityId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)16193, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRacingBetsMatchInfoRequestAsync_003Ed__39>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RacingBetsMatchInfoResponse val3 = (RacingBetsMatchInfoResponse)val2.GetResult();
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 23806);
					}
					else
					{
						RacingBetsModel.Instance.OnRacingBetsMatchInfoRefresh(val3);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRacingBetsMatchRoundActionRequestAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		public int legMatchId;

		public int roundId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Expected Obj, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<IMessage> val2;
				if (num != 0)
				{
					RacingBetMatchRoundActionRequest val = RacingBetMatchRoundActionRequest.Create();
					val.ActivityId = activityId;
					val.LegMatchId = legMatchId;
					val.Order = roundId;
					val2 = Net.Instance.CallAsync((ERequestMessageId)25992, (IMessage)(object)val, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRacingBetsMatchRoundActionRequestAsync_003Ed__35>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RacingBetMatchRoundActionResponse val3 = (RacingBetMatchRoundActionResponse)val2.GetResult();
				if (val3 == null)
				{
					result = false;
				}
				else if ((int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 26955);
					result = false;
				}
				else
				{
					RacingBetsModel.Instance.RacingBetsMatchRoundRefresh(legMatchId, val3.Rounds, needRequireNextRound: true);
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

	private bool IsShowDangoFrameTipView;

	private TimerHandle? RefreshOddsTimeTimers;

	private TimerHandle? LegMatchStateChangeTimer;

	private static RacingBetsController? _Instance;

	public static RacingBetsController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_RaceHorseGuide";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new RacingBetsActivityView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		RacingBetsSeasonData racingBetsSeasonData = new RacingBetsSeasonData();
		RacingBetsModel.Instance.SetRacingBetsSeasonData(racingBetsSeasonData);
		return racingBetsSeasonData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override bool OnInit()
	{
		IsShowDangoFrameTipView = false;
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<RacingBetsSeasonData>(EEventName.OnRacingBetsDataRefresh, OnRacingBetsDataInit);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)WorldDoneAndCloseLoading);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)HandleRacingBetsFrameViewShow);
		EventSystem.Instance.Add(EEventName.LeaveInstanceDungeon, (Action)OnLeaveDungeon);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnRacingBetsDataRefresh, (Delegate)new Action<RacingBetsSeasonData>(OnRacingBetsDataInit));
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)WorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)HandleRacingBetsFrameViewShow);
		EventSystem.Instance.Remove(EEventName.LeaveInstanceDungeon, (Action)OnLeaveDungeon);
	}

	protected override bool OnClear()
	{
		IsShowDangoFrameTipView = false;
		if (RefreshOddsTimeTimers != null)
		{
			TimerSystem.RealTimeInstance.Remove(RefreshOddsTimeTimers);
			RefreshOddsTimeTimers = null;
		}
		if (LegMatchStateChangeTimer != null)
		{
			TimerSystem.RealTimeInstance.Remove(LegMatchStateChangeTimer);
			LegMatchStateChangeTimer = null;
		}
		return true;
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.RacingBetsDangoActivityOpenTips);
	}

	private void WorldDoneAndCloseLoading()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable val = InstanceDungeonConfig.Instance?.GetConfig(instanceId);
		if (val.HasValue)
		{
			InstanceDungeon value = val.Value;
			if (value.InstSubType == 31)
			{
				int consoleVariableIntValue = UKismetSystemLibrary.GetConsoleVariableIntValue("r.RayTracing.Shadows");
				int consoleVariableIntValue2 = UKismetSystemLibrary.GetConsoleVariableIntValue("r.NGX.DLSS.Enable");
				RacingBetsModel.Instance.SetVisionValue(consoleVariableIntValue, consoleVariableIntValue2);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.RayTracing.Shadows 0", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Enable 0", (APlayerController)null);
			}
		}
	}

	private void HandleRacingBetsFrameViewShow()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			if (IsShowDangoFrameTipView)
			{
				UiManager.Instance.CloseView(EUiViewName.RacingBetsDangoFrameTipView);
				IsShowDangoFrameTipView = false;
			}
			return;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable val = InstanceDungeonConfig.Instance?.GetConfig(instanceId);
		if (val.HasValue)
		{
			InstanceDungeon value = val.Value;
			if (value.InstSubType == 31)
			{
				BP_DiceOL_C obj = UKuroCollectActorComponent.GetActorWithTag(FNameUtil.GetDynamicFName("DiceBp").Value, (ECollectActorType)1) as BP_DiceOL_C;
				if (obj != null)
				{
					((AActor)obj).SetActorHiddenInGame(true);
				}
				if (!IsShowDangoFrameTipView)
				{
					UiManager.Instance.OpenView(EUiViewName.RacingBetsDangoFrameTipView);
					IsShowDangoFrameTipView = true;
				}
				return;
			}
		}
		if (IsShowDangoFrameTipView)
		{
			UiManager.Instance.CloseView(EUiViewName.RacingBetsDangoFrameTipView);
			IsShowDangoFrameTipView = false;
		}
	}

	private void OnLeaveDungeon()
	{
		if (RacingBetsModel.Instance.CheckInRacingBetsDungeon())
		{
			int rayTracingShadowsValue = RacingBetsModel.Instance.RayTracingShadowsValue;
			int dlssValue = RacingBetsModel.Instance.DlssValue;
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.RayTracing.Shadows {rayTracingShadowsValue}", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.NGX.DLSS.Enable {dlssValue}", (APlayerController)null);
		}
	}

	private void OnRacingBetsDataInit(RacingBetsSeasonData seasonData)
	{
		TryRegisterNextDangoOddsUpdateRequest(seasonData);
		TryRegisterLegMatchStateChange(seasonData);
	}

	public void TryRegisterNextDangoOddsUpdateRequest(RacingBetsSeasonData seasonData)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		RacingBetsLegMatchData curLegMatchData = seasonData.GetCurLegMatchData();
		if (curLegMatchData == null)
		{
			return;
		}
		double num = curLegMatchData.NextOddsRateRefreshTime - TimeUtil.Instance.GetServerTimeStamp();
		if (!(num < 0.0))
		{
			if (RefreshOddsTimeTimers != null)
			{
				TimerSystem.RealTimeInstance.Remove(RefreshOddsTimeTimers);
				RefreshOddsTimeTimers = null;
			}
			RefreshOddsTimeTimers = TimerSystem.RealTimeInstance.Delay((TTimerAction)RacingBetsUpdateOddsRequest, (float)num, (Stat)null, (string)null, false, 1f);
		}
	}

	public void TryRegisterLegMatchStateChange(RacingBetsSeasonData seasonData)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		if (seasonData == null)
		{
			return;
		}
		RacingBetsLegMatchData curLegMatchData = seasonData.GetCurLegMatchData();
		if (curLegMatchData == null)
		{
			return;
		}
		double num = TimeUtil.Instance.SetTimeMillisecond(curLegMatchData.GetLegRemindTime());
		if (!(num <= 0.0))
		{
			if (LegMatchStateChangeTimer != null)
			{
				TimerSystem.RealTimeInstance.Remove(LegMatchStateChangeTimer);
				LegMatchStateChangeTimer = null;
			}
			LegMatchStateChangeTimer = TimerSystem.RealTimeInstance.Delay((TTimerAction)OnLegMatchStateChange, (float)num, (Stat)null, (string)null, false, 1f);
		}
	}

	public void TryStartRacingBetsGaming(int legMatchId)
	{
		if (ConfirmBoxController.Instance.CheckIsConfirmBoxOpen())
		{
			return;
		}
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		RacingBetsLegMatchData racingBetsLegMatchData = RacingBetsModel.Instance.GetRacingBetsLegMatchData(legMatchId);
		if (racingBetsLegMatchData != null && racingBetsSeasonData != null)
		{
			ERacingBetsLegMatchState legMatchState = racingBetsLegMatchData.GetLegMatchState();
			if (RacingBetsModel.Instance.GetIsFromActivityOpenDungeon() && legMatchState == ERacingBetsLegMatchState.MatchPeriod)
			{
				RacingBetMatchActionRequest(racingBetsSeasonData.Id, racingBetsLegMatchData.Id);
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.RacingBetsWatchGameRecord, racingBetsLegMatchData.Id);
			}
		}
	}

	private void OnLegMatchStateChange(float _)
	{
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		if (racingBetsSeasonData != null)
		{
			TryRegisterLegMatchStateChange(racingBetsSeasonData);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, racingBetsSeasonData.Id);
		}
	}

	public bool TryOpenRacingBetsLegMatchResultView()
	{
		RacingBetLegMatchResultNotify legMatchResultData = RacingBetsModel.Instance.GetLegMatchResultData();
		if (legMatchResultData == null)
		{
			return false;
		}
		if (legMatchResultData.BetDangoRank == 1)
		{
			UiManager.Instance.OpenView(EUiViewName.RacingBetsSuccessTip, legMatchResultData);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.RacingBetsFailTip, legMatchResultData);
		}
		RacingBetsModel.Instance.SetLegMatchResultData(null);
		return true;
	}

	public void TryLeaveRacingBetsDungeon()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (RacingBetsModel.Instance.CheckInRacingBetsDungeon())
		{
			if (RacingBetsModel.Instance.IsDungeonPlaying)
			{
				RacingBetsModel.Instance.LeaveDungeonOnEnd = true;
				RacingBetsModel.Instance.RacingBetsAbortDungeon();
			}
			else
			{
				UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0));
			}
		}
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)26101, (Action<IMessage, CallbackStatus>)OnRacingBetsPlayerInfoUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)20435, (Action<IMessage, CallbackStatus>)OnRacingBetsTaskNotify);
		Net.Instance.Register((ENotifyMessageId)15808, (Action<IMessage, CallbackStatus>)OnRacingBetLegMatchResultNotify);
		Net.Instance.Register((ENotifyMessageId)22580, (Action<IMessage, CallbackStatus>)OnRacingBetLegMatchSettleNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26101);
		Net.Instance.UnRegister((ENotifyMessageId)20435);
		Net.Instance.UnRegister((ENotifyMessageId)15808);
		Net.Instance.UnRegister((ENotifyMessageId)22580);
	}

	public void RacingBetsGearRequest(int activityId, RacingBetsLegMatchData legMatchData, int dangoId, int gearId, int costCount)
	{
		RacingBetsGearRequest val = RacingBetsGearRequest.Create();
		val.ActivityId = activityId;
		val.LegMatchId = legMatchData.Id;
		val.DangoId = dangoId;
		val.GearId = gearId;
		val.Cash = costCount;
		val.OddsVersion = legMatchData.OddsVersion;
		Net.Instance.Call((ERequestMessageId)16864, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RacingBetsGearResponse val2 = (RacingBetsGearResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25216);
				}
				else
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Dango_BetPage_BetSuccess");
					RacingBetsModel.Instance.OnPlayerInfoUpdate(val2.PlayerInfo);
					EventSystem.Instance.Emit(EEventName.OnRacingBetsBettingInfoUpdate, dangoId, p2: true);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
				}
			}
		}), 0);
	}

	public void RacingBetsGearRefundRequest(int activityId, RacingBetsLegMatchData legMatchData, int dangoId)
	{
		RacingBetsGearRefundRequest val = RacingBetsGearRefundRequest.Create();
		val.ActivityId = activityId;
		val.LegMatchId = legMatchData.Id;
		val.DangoId = dangoId;
		Net.Instance.Call((ERequestMessageId)21358, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RacingBetsGearRefundResponse val2 = (RacingBetsGearRefundResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17064);
				}
				else
				{
					RacingBetsModel.Instance.OnPlayerInfoUpdate(val2.PlayerInfo);
					ScrollingTipsController.Instance.ShowTipsByTextId("Dango_BetPage_CancelSuccess");
					EventSystem.Instance.Emit(EEventName.OnRacingBetsBettingInfoUpdate, dangoId, p2: false);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
				}
			}
		}), 0);
	}

	public void RacingBetsRankRequest(int activityId, Action? callback = null)
	{
		RacingBetsRankRequest val = RacingBetsRankRequest.Create();
		val.ActivityId = activityId;
		Net.Instance.Call((ERequestMessageId)24245, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			RacingBetsRankResponse val2 = (RacingBetsRankResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 2700044)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("Dango_RankPage_EmptyInfo");
				}
				else if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 27022);
				}
				else
				{
					RacingBetsModel.Instance.RacingBetsRankRefresh(val2);
					callback?.Invoke();
				}
			}
		}), 0);
	}

	public void RacingBetsTaskRewardRequest(int taskId)
	{
		RacingBetsTaskRewardRequest val = RacingBetsTaskRewardRequest.Create();
		val.TaskId = taskId;
		Net.Instance.Call((ERequestMessageId)27100, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RacingBetsTaskRewardResponse val2 = (RacingBetsTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26680);
				}
				int id = RacingBetsModel.Instance.GetRacingBetsSeasonData().Id;
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, id);
			}
		}), 0);
	}

	public void RacingBetsUpdateOddsRequest(float _)
	{
		RacingBetsUpdateOddsRequest val = RacingBetsUpdateOddsRequest.Create();
		RacingBetsSeasonData seasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		RacingBetsLegMatchData curLegMatchData = seasonData.GetCurLegMatchData();
		val.ActivityId = seasonData.Id;
		val.LegMatchId = curLegMatchData.Id;
		Net.Instance.Call((ERequestMessageId)15700, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? val3) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RacingBetsUpdateOddsResponse val2 = (RacingBetsUpdateOddsResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15335);
				}
				else
				{
					RacingBetsModel.Instance.OnRacingBetsOddsUpdate(val2);
					TryRegisterNextDangoOddsUpdateRequest(seasonData);
					EventSystem.Instance.Emit(EEventName.OnRacingBetsDangoOddsUpdate);
				}
			}
		}), 0);
	}

	private void OnRacingBetsPlayerInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RacingBetsPlayerInfoUpdateNotify val = (RacingBetsPlayerInfoUpdateNotify)msg;
		RacingBetsModel.Instance.OnPlayerInfoUpdate(val.PlayerInfo);
		EventSystem.Instance.Emit(EEventName.OnRacingBetsPlayerInfoUpdate);
	}

	private void OnRacingBetsTaskNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RacingBetsTaskNotify message = (RacingBetsTaskNotify)msg;
		RacingBetsModel.Instance.OnRacingBetsTaskNotify(message);
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		if (racingBetsSeasonData != null)
		{
			EventSystem.Instance.Emit(EEventName.OnRacingBetsRewardRefresh);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, racingBetsSeasonData.Id);
		}
	}

	private void OnRacingBetLegMatchResultNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RacingBetLegMatchResultNotify message = (RacingBetLegMatchResultNotify)msg;
		RacingBetsModel.Instance.OnRacingBetsMatchResultNotify(message);
	}

	private void OnRacingBetLegMatchSettleNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RacingBetLegMatchSettleNotify val = (RacingBetLegMatchSettleNotify)msg;
		RacingBetsModel.Instance.RefreshLegMatchResult(val.Result);
		EventSystem.Instance.Emit(EEventName.OnRacingBetsLegMatchEnd, val.Result.LegMatchId);
	}

	public void RacingBetMatchActionRequest(int activityId, int legMatchId)
	{
		RacingBetMatchActionRequest val = RacingBetMatchActionRequest.Create();
		val.ActivityId = activityId;
		val.LegMatchId = legMatchId;
		Net.Instance.Call((ERequestMessageId)17176, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RacingBetMatchActionResponse val2 = (RacingBetMatchActionResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26676);
				}
				else
				{
					RacingBetsModel.Instance.RacingBetsMatchStart(legMatchId, val2);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRacingBetsMatchRoundActionRequestAsync_003Ed__35))]
	public UniTask<bool> RacingBetsMatchRoundActionRequestAsync(int activityId, int legMatchId, int roundId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRacingBetsMatchRoundActionRequestAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.activityId = activityId;
		obj.legMatchId = legMatchId;
		obj.roundId = roundId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRacingBetsMatchRoundActionRequestAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RacingBetsMatchInfoRequest(int activityId, int legMatchId)
	{
		RacingBetMatchInfoRequest val = RacingBetMatchInfoRequest.Create();
		val.ActivityId = activityId;
		val.LegMatchId = legMatchId;
		Net.Instance.Call((ERequestMessageId)21713, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RacingBetMatchInfoResponse val2 = (RacingBetMatchInfoResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15380);
				}
				else
				{
					RacingBetsModel.Instance.RacingBetsMatchPreview(legMatchId, val2);
				}
			}
		}), 0);
	}

	public void RacingBetsRepeatedTaskRewardRequest(List<int> taskId)
	{
		RacingBetsRepeatedTaskRewardRequest val = RacingBetsRepeatedTaskRewardRequest.Create();
		val.TaskId.AddRange((IEnumerable<int>)taskId);
		Net.Instance.Call((ERequestMessageId)17660, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RacingBetsRepeatedTaskRewardResponse val2 = (RacingBetsRepeatedTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19364);
				}
				int id = RacingBetsModel.Instance.GetRacingBetsSeasonData().Id;
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, id);
			}
		}), 0);
	}

	public void RacingBetsCloseSettleMenuRequest(int legMatchId)
	{
		RacingBetsCloseSettleMenuRequest val = RacingBetsCloseSettleMenuRequest.Create();
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		val.ActivityId = racingBetsSeasonData.Id;
		val.LegMatchId = legMatchId;
		Net.Instance.Call((ERequestMessageId)28182, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RacingBetsCloseSettleMenuResponse val2 = (RacingBetsCloseSettleMenuResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29906);
				}
				else
				{
					RacingBetsModel.Instance.OnRacingBetsCloseSettleMenu(legMatchId);
				}
			}
		}), 0);
	}

	[AsyncStateMachine(typeof(_003CRacingBetsMatchInfoRequestAsync_003Ed__39))]
	public UniTask RacingBetsMatchInfoRequestAsync(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRacingBetsMatchInfoRequestAsync_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRacingBetsMatchInfoRequestAsync_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RacingBetsBulletScreenRequest(int bulletScreenId)
	{
		RacingBetsBulletScreenRequest val = RacingBetsBulletScreenRequest.Create();
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		val.ActivityId = racingBetsSeasonData.Id;
		val.LegMatchId = RacingBetsModel.Instance.DungeonMatchId;
		val.BulletScreenId = bulletScreenId;
		val.ActionIndex = RacingBetsModel.Instance.GetCommandActionIndex();
		Net.Instance.Call((ERequestMessageId)16720, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			RacingBetsBulletScreenResponse val2 = (RacingBetsBulletScreenResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20431);
				}
				else
				{
					EventSystem.Instance.Emit(EEventName.OnRacingBetsPushBulletScreen, (IReadOnlyList<int>)new List<int> { bulletScreenId }, true);
				}
			}
		}), 0);
	}

	public static RacingBetsController GetOrCreateInstance()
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
		_Instance = new RacingBetsController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RacingBetsController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
