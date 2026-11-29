using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.GamePlay.DollGrab;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabMachineClawState;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

[Controller(0)]
[TickController(0)]
public class DollGrabMachineController : ControllerBase
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__68_0;

		internal void _003CSetBindingInGrabSequence_003Eb__68_0(float _)
		{
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.SimpleLevelSequence, "SimpleLevelSequenceProcess", null, DollGrabModel.Instance.DollGrabMachineGlobalConfig?.黑幕淡出时间 ?? 0f);
		}
	}

	private SceneItemDollGrabMachineComponent? DollGrabMachineComponent;

	private readonly HashSet<string> PressedKey = new HashSet<string>();

	private bool IsGameplayReadyInternal;

	private bool IsInCountdownInternal;

	private readonly HashSet<SceneItemDollGrabMachineComponent> DollGrabMachineComponentSet = new HashSet<SceneItemDollGrabMachineComponent>();

	private readonly HashSet<SceneItemDollGrabMachineComponent> TickComponentSet = new HashSet<SceneItemDollGrabMachineComponent>();

	private float RemainingTimeLimitInternal;

	private float RemainingTimeInternal;

	private float AddRemainingTimeInternal;

	private int? ScreenEffectHandle;

	private bool IsDangerousCountdownInternal;

	private AKuroLevelSequenceActor? ShowSequenceActor;

	private SceneSubCamera? ShowSequenceCamera;

	private EDollGrabMachineEndReason? IsCachePreExitReason;

	private bool IsRequesting;

	private static DollGrabMachineController? _Instance;

	public bool IsGameplayReady => IsGameplayReadyInternal;

	public bool IsEndlessMode => DollGrabMachineComponent?.IsEndlessMode ?? false;

	public int LeaveDollCount => DollGrabMachineComponent?.LeaveDollCount ?? 0;

	public List<IGrabItemData>? CurrentDropItemList => DollGrabMachineComponent?.CurrentDropItemList;

	public float PlayCost => DollGrabMachineComponent?.PlayCost ?? 0f;

	public bool HasGrabbingActor => DollGrabMachineComponent?.HasGrabbingActor ?? false;

	public EDollGrabMachineClawState? ClawState => DollGrabMachineComponent?.ClawState?.ClawState;

	public bool IsDangerousCountdown => IsDangerousCountdownInternal;

	public IDollGrabInfiniteRewardData? EndlessRewardData => DollGrabMachineComponent?.EndlessRewardData;

	public SceneItemDollGrabMachineComponent? CurrentDollGrabMachineComponent => DollGrabMachineComponent;

	public float RemainingTime => RemainingTimeInternal;

	public float RemainingTimeLimit => RemainingTimeLimitInternal;

	public float AddRemainingTime => AddRemainingTimeInternal;

	public static DollGrabMachineController Instance => _Instance;

	protected override bool OnInit()
	{
		Log.Instance.Info((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineController] 初始化", default(ReadOnlySpan<(string, object)>));
		DollGrabModel.Instance.LoadDollGrabMachineGlobalConfig();
		((ControllerBase)this).PauseTick();
		return true;
	}

	public void RegisterDollGrabMachine(SceneItemDollGrabMachineComponent comp)
	{
		if (!DollGrabMachineComponentSet.Contains(comp))
		{
			DollGrabMachineComponentSet.Add(comp);
			DollGrabModel.Instance.LoadDollGrabClawSequence(OnDollGrabClawSequenceLoaded);
		}
	}

	public void UnregisterDollGrabMachine(SceneItemDollGrabMachineComponent comp)
	{
		if (DollGrabMachineComponentSet.Contains(comp))
		{
			DollGrabMachineComponentSet.Remove(comp);
			if (DollGrabMachineComponent == comp && IsInCountdownInternal)
			{
				PreExitDollGrabMachine(EDollGrabMachineEndReason.Exception);
			}
			if (DollGrabMachineComponentSet.Count == 0)
			{
				DollGrabModel.Instance.DollGrabClawSequence = null;
			}
		}
	}

	private void OnDollGrabClawSequenceLoaded()
	{
		foreach (SceneItemDollGrabMachineComponent item in DollGrabMachineComponentSet)
		{
			item.OnClawSequenceLoaded();
		}
	}

	public void StartDollGrabMachine(IDollGrab config)
	{
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(config.TargetDollGrabMachineId);
		if (!entityByPbDataId || !(Entity)(object)entityByPbDataId.Entity)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[StartDollGrabMachine] 娃娃机实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)config.TargetDollGrabMachineId)));
			return;
		}
		DollGrabMachineComponent = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemDollGrabMachineComponent>();
		if (DollGrabMachineComponent == null)
		{
			Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[StartDollGrabMachine] 娃娃机实体没有SceneItemDollGrabMachineComponent组件", new ReadOnlySpan<(string, object)>(("entityId", (object)config.TargetDollGrabMachineId)));
			return;
		}
		if (!EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(entityByPbDataId, EEventName.RemoveEntity, OnDollGrabEntityDestroy))
		{
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(entityByPbDataId, EEventName.RemoveEntity, OnDollGrabEntityDestroy);
		}
		DollGrabMachineComponent.StartDissolve();
		TsInteractionUtils.RegisterOpenViewName(EUiViewName.DollGrabMachineView);
		if (IsEndlessMode && GuideController.Instance.TryStartGuide(34303))
		{
			EventSystem.Instance.Add<int>(EEventName.GuideGroupFinished, OnGuideFinish);
			EventSystem.Instance.Add<int>(EEventName.GuideGroupBreak, OnGuideFinish);
			EventSystem.Instance.Add<int>(EEventName.GuideGroupRest, OnGuideFinish);
		}
		else
		{
			OnGuideFinish(34303);
		}
		if (!EventSystem.Instance.Has<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(EEventName.OnTeamLivingStateChange, OnTeamLivingStateChange))
		{
			EventSystem.Instance.Add<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(EEventName.OnTeamLivingStateChange, OnTeamLivingStateChange);
		}
	}

	private void OnGuideFinish(int groupId)
	{
		if (groupId == 34303)
		{
			if (EventSystem.Instance.Has<int>(EEventName.GuideGroupFinished, OnGuideFinish))
			{
				EventSystem.Instance.Remove<int>(EEventName.GuideGroupFinished, OnGuideFinish);
			}
			if (EventSystem.Instance.Has<int>(EEventName.GuideGroupBreak, OnGuideFinish))
			{
				EventSystem.Instance.Remove<int>(EEventName.GuideGroupBreak, OnGuideFinish);
			}
			if (EventSystem.Instance.Has<int>(EEventName.GuideGroupRest, OnGuideFinish))
			{
				EventSystem.Instance.Remove<int>(EEventName.GuideGroupRest, OnGuideFinish);
			}
			UiManager.Instance.OpenView(EUiViewName.DollGrabMachineView);
			if (!EventSystem.Instance.Has<EUiViewName, int>(EEventName.CloseView, OnCloseDollGrabMachineView))
			{
				EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseDollGrabMachineView);
			}
			int pbDataId = ((EntityComponent)DollGrabMachineComponent).Entity.GetComponent<CreatureDataComponent>().GetPbDataId();
			EventSystem.Instance.Emit(EEventName.OnDollGrabMachineGameplayStateChanged, pbDataId, p2: true);
		}
	}

	private void StartDollGrabMachineInternal()
	{
		DollGarbStartRequest val = DollGarbStartRequest.Create();
		val.EntityIncId = ((EntityComponent)DollGrabMachineComponent).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
		IsRequesting = true;
		IsInCountdownInternal = false;
		Net.Instance.Call((ERequestMessageId)19234, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			DollGarbStartResponse val2 = (DollGarbStartResponse)msg;
			IsRequesting = false;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[StartDollGrabMachine] 开启玩法请求失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)val2.ErrorCode)));
				}
				else
				{
					IsGameplayReadyInternal = true;
					DollGrabMachineComponent.OnStartDollGrabMachine();
					RemainingTimeInternal = DollGrabMachineComponent.TimeLimit * 1000f;
					RemainingTimeLimitInternal = RemainingTimeInternal;
					UiManager.Instance.OpenView(EUiViewName.DollGrabFloatCountDownView);
					if (!EventSystem.Instance.Has<float>(EEventName.OnDollGrabMachineRemainingTimeAdd, OnAddRemainingTime))
					{
						EventSystem.Instance.Add<float>(EEventName.OnDollGrabMachineRemainingTimeAdd, OnAddRemainingTime);
					}
				}
			}
		}), 0);
	}

	public void RegisterTick(SceneItemDollGrabMachineComponent comp)
	{
		if (!TickComponentSet.Contains(comp))
		{
			TickComponentSet.Add(comp);
			((ControllerBase)this).ResumeTick();
		}
	}

	public void UnregisterTick(SceneItemDollGrabMachineComponent comp)
	{
		if (TickComponentSet.Contains(comp))
		{
			TickComponentSet.Remove(comp);
			if (TickComponentSet.Count == 0)
			{
				((ControllerBase)this).PauseTick();
			}
		}
	}

	public bool CheckRegisterTick(SceneItemDollGrabMachineComponent comp)
	{
		return TickComponentSet.Contains(comp);
	}

	protected override void OnTick(float delta)
	{
		((ControllerBase)this).OnTick(delta);
		if (IsGameplayReadyInternal)
		{
			RemainingTimeInternal -= delta;
			AddRemainingTimeInternal -= delta;
			if (AddRemainingTimeInternal < 0f)
			{
				AddRemainingTimeInternal = 0f;
			}
			if (RemainingTimeInternal <= 0f)
			{
				PreExitDollGrabMachine(EDollGrabMachineEndReason.TimeUp);
			}
			else
			{
				if (RemainingTimeInternal < DollGrabModel.Instance.DangerousCountdown && !IsDangerousCountdown)
				{
					ToggleScreenEffect(toggle: true);
					IsDangerousCountdownInternal = true;
					EventSystem.Instance.Emit(EEventName.OnDollGrabMachineDangerousCountdown, p1: true);
				}
				if (RemainingTimeInternal >= DollGrabModel.Instance.DangerousCountdown && IsDangerousCountdown)
				{
					ToggleScreenEffect(toggle: false);
					IsDangerousCountdownInternal = false;
					EventSystem.Instance.Emit(EEventName.OnDollGrabMachineDangerousCountdown, p1: false);
				}
			}
		}
		foreach (SceneItemDollGrabMachineComponent item in TickComponentSet)
		{
			item.ExecuteTick(delta);
		}
	}

	public void OnClickMoveInput(string name, InputDistributeDefine.EActionType actionType)
	{
		if (!IsAllowMoveInput())
		{
			return;
		}
		DgmClawBaseMoveState clawState = DollGrabMachineComponent.ClawState;
		if (clawState == null || clawState.ClawState != EDollGrabMachineClawState.Idle)
		{
			DgmClawBaseMoveState clawState2 = DollGrabMachineComponent.ClawState;
			if (clawState2 == null || clawState2.ClawState != EDollGrabMachineClawState.Release)
			{
				DgmClawBaseMoveState clawState3 = DollGrabMachineComponent.ClawState;
				if (clawState3 == null || clawState3.ClawState != EDollGrabMachineClawState.Grabbing)
				{
					DollGrabMachineComponent.ClawMoveDirection.Y = 0f;
					DollGrabMachineComponent.ClawMoveDirection.X = 0f;
					PressedKey.Clear();
					return;
				}
			}
		}
		if (actionType == InputDistributeDefine.EActionType.Press)
		{
			PressedKey.Add(name);
		}
		else
		{
			PressedKey.Remove(name);
		}
		DollGrabMachineComponent.ClawMoveDirection.Y = 0f;
		DollGrabMachineComponent.ClawMoveDirection.X = 0f;
		foreach (string item in PressedKey)
		{
			switch (item)
			{
			case "向前移动":
				DollGrabMachineComponent.ClawMoveDirection.Y--;
				break;
			case "向后移动":
				DollGrabMachineComponent.ClawMoveDirection.Y++;
				break;
			case "向左移动":
				DollGrabMachineComponent.ClawMoveDirection.X--;
				break;
			case "向右移动":
				DollGrabMachineComponent.ClawMoveDirection.X++;
				break;
			}
		}
	}

	public void OnAxisMoveInput(string name, float value)
	{
		if (!IsAllowMoveInput())
		{
			return;
		}
		DgmClawBaseMoveState clawState = DollGrabMachineComponent.ClawState;
		if (clawState == null || clawState.ClawState != EDollGrabMachineClawState.Idle)
		{
			DgmClawBaseMoveState clawState2 = DollGrabMachineComponent.ClawState;
			if (clawState2 == null || clawState2.ClawState != EDollGrabMachineClawState.Release)
			{
				DgmClawBaseMoveState clawState3 = DollGrabMachineComponent.ClawState;
				if (clawState3 == null || clawState3.ClawState != EDollGrabMachineClawState.Grabbing)
				{
					DollGrabMachineComponent.ClawMoveDirection.Y = 0f;
					DollGrabMachineComponent.ClawMoveDirection.X = 0f;
					PressedKey.Clear();
					return;
				}
			}
		}
		switch (name)
		{
		case "NavigationTopDown":
		case "UiMoveForward":
			DollGrabMachineComponent.ClawMoveDirection.Y = 0f - value;
			break;
		case "NavigationLeftRight":
		case "UiMoveRight":
			DollGrabMachineComponent.ClawMoveDirection.X = value;
			break;
		}
	}

	public bool IsAllowMoveInput()
	{
		if (IsGameplayReadyInternal)
		{
			return DollGrabMachineComponent != null;
		}
		return false;
	}

	public void OnClickStart()
	{
		if (IsRequesting || DollGrabMachineComponent == null)
		{
			return;
		}
		DollGarbInsertCoinRequest val = DollGarbInsertCoinRequest.Create();
		val.EntityIncId = ((EntityComponent)DollGrabMachineComponent).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
		IsRequesting = true;
		Net.Instance.Call((ERequestMessageId)28054, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Invalid comparison between Unknown and I4
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			DollGarbInsertCoinResponse val2 = (DollGarbInsertCoinResponse)msg;
			IsRequesting = false;
			if (val2 != null)
			{
				ErrorCode errorCode = val2.ErrorCode;
				if ((int)errorCode != 0)
				{
					if ((int)errorCode == 400032)
					{
						ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DollGrabMachineNoEnoughItem)
						{
							FunctionMap = { [1] = () =>
							{
								PreExitDollGrabMachine(EDollGrabMachineEndReason.Exit);
							} }
						};
						ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
						Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[StartDollGrabMachine] 玩家贝币不足", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[StartDollGrabMachine] 开启玩法请求失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)val2.ErrorCode)));
					}
				}
				else
				{
					IsInCountdownInternal = true;
					if (!IsEndlessMode)
					{
						AudioSystem.Instance.PostEvent("play_interact_crane_game_ui_insert_coin_01");
					}
					EventSystem.Instance.Emit<Action>(EEventName.OnDollGrabMachineStartCoolDown, StartDollGrabMachineInternal);
				}
			}
		}), 0);
	}

	public void OnClickGrab()
	{
		if (IsGameplayReadyInternal && !(!(EntityComponent)(object)DollGrabMachineComponent))
		{
			DgmClawBaseMoveState clawState = DollGrabMachineComponent.ClawState;
			if (clawState != null && clawState.ClawState == EDollGrabMachineClawState.Idle)
			{
				AudioSystem.Instance.PostEvent("play_nteract_crane_game_crane_open");
				DollGrabMachineComponent.ChangeClawState(EDollGrabMachineClawState.Grabbing);
			}
		}
	}

	public void PreExitDollGrabMachine(EDollGrabMachineEndReason reason, bool needResume = false)
	{
		if (IsRequesting || DollGrabMachineComponent == null)
		{
			if (IsRequesting && DollGrabMachineComponent != null)
			{
				IsCachePreExitReason = reason;
			}
		}
		else if (!IsGameplayReadyInternal && !IsInCountdownInternal)
		{
			if (reason == EDollGrabMachineEndReason.Exit || reason == EDollGrabMachineEndReason.Exception)
			{
				ExitDollGrabMachine();
			}
		}
		else if (needResume)
		{
			IsRequesting = true;
			DollGrabPauseEndRequest val = DollGrabPauseEndRequest.Create();
			val.EntityIncId = ((EntityComponent)DollGrabMachineComponent).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
			Net.Instance.Call((ERequestMessageId)26393, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				DollGrabPauseEndResponse val2 = (DollGrabPauseEndResponse)msg;
				IsRequesting = false;
				if (val2 != null)
				{
					if ((int)val2.ErrorCode != 0)
					{
						Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[PauseDollGrabMachine] Proto_DollGrabPauseEndRequest fail", new ReadOnlySpan<(string, object)>(("errorCode", (object)val2.ErrorCode)));
					}
					else
					{
						((ControllerBase)this).ResumeTick();
						DollGrabMachineComponent.ResumeDollGrabMachine();
						EventSystem.Instance.Emit(EEventName.OnDollGrabMachineResume);
						onStopDollGrabMachine();
					}
				}
			}), 0);
		}
		else
		{
			onStopDollGrabMachine();
		}
		void onStopDollGrabMachine()
		{
			DollGrabStopRequest val2 = DollGrabStopRequest.Create();
			val2.EntityIncId = ((EntityComponent)DollGrabMachineComponent).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
			IsRequesting = true;
			Net.Instance.Call((ERequestMessageId)22915, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				DollGrabStopResponse val3 = (DollGrabStopResponse)msg;
				IsRequesting = false;
				if (val3 != null)
				{
					if ((int)val3.ErrorCode != 0)
					{
						Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[OnClickEsc] Proto_DollGrabStopRequest", new ReadOnlySpan<(string, object)>(("errorCode", (object)val3.ErrorCode)));
					}
					EventSystem.Instance.Emit(EEventName.OnDollGrabMachineEnd, reason);
					DollGrabMachineComponent?.OnStopDollGrabMachine(val3);
					IsGameplayReadyInternal = false;
					PressedKey.Clear();
					RemainingTimeInternal = 0f;
					RemainingTimeLimitInternal = 0f;
					AddRemainingTimeInternal = 0f;
					IsInCountdownInternal = false;
					IsCachePreExitReason = null;
					ToggleScreenEffect(toggle: false);
					IsDangerousCountdownInternal = false;
					if (reason == EDollGrabMachineEndReason.Exception)
					{
						ExitDollGrabMachine();
					}
				}
			}), 0);
		}
	}

	public void ExitDollGrabMachine()
	{
		if (EventSystem.Instance.Has<float>(EEventName.OnDollGrabMachineRemainingTimeAdd, OnAddRemainingTime))
		{
			EventSystem.Instance.Remove<float>(EEventName.OnDollGrabMachineRemainingTimeAdd, OnAddRemainingTime);
		}
		if (DollGrabMachineComponent != null && ((EntityComponent)DollGrabMachineComponent).Entity != null)
		{
			DollGrabMachineComponent.StopDissolve();
			int pbDataId = ((EntityComponent)DollGrabMachineComponent).Entity.GetComponent<CreatureDataComponent>().GetPbDataId();
			EventSystem.Instance.Emit(EEventName.OnDollGrabMachineGameplayStateChanged, pbDataId, p2: false);
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(pbDataId);
			if (entityByPbDataId != null && EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(entityByPbDataId, EEventName.RemoveEntity, OnDollGrabEntityDestroy))
			{
				EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(entityByPbDataId, EEventName.RemoveEntity, OnDollGrabEntityDestroy);
			}
		}
		if (EventSystem.Instance.Has<EUiViewName, int>(EEventName.CloseView, OnCloseDollGrabMachineView))
		{
			EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseDollGrabMachineView);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.DollGrabMachineView))
		{
			UiManager.Instance.CloseView(EUiViewName.DollGrabMachineView);
		}
		EventSystem.Instance.Remove<bool, ETeamGroupType, ETeamLivingState, ETeamLivingState>(EEventName.OnTeamLivingStateChange, OnTeamLivingStateChange);
		DollGrabModel.Instance.ExecuteRestorePlayerCamera("DollGrabMachineFixCamera", () =>
		{
			OnStartShowGrabSequence();
		});
	}

	public void RestartDollGrabMachine()
	{
		EventSystem.Instance.Emit(EEventName.OnDollGrabMachineRestart);
	}

	public void PauseDollGrabMachine(bool isHelp = false)
	{
		if (DollGrabMachineComponent == null || IsRequesting)
		{
			return;
		}
		if (!IsGameplayReadyInternal)
		{
			if (isHelp)
			{
				if (IsEndlessMode)
				{
					HelpController.Instance.OpenHelpById(671);
				}
				else
				{
					UiManager.Instance.OpenView(EUiViewName.DollGrabMachineHelpInfoView);
				}
			}
			else
			{
				PreExitDollGrabMachine(EDollGrabMachineEndReason.Exit);
			}
			return;
		}
		IsRequesting = true;
		DollGrabPauseStartRequest val = DollGrabPauseStartRequest.Create();
		val.EntityIncId = ((EntityComponent)DollGrabMachineComponent).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
		Net.Instance.Call((ERequestMessageId)17644, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			DollGrabPauseStartResponse val2 = (DollGrabPauseStartResponse)msg;
			IsRequesting = false;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[PauseDollGrabMachine] Proto_DollGrabPauseStartRequest fail", new ReadOnlySpan<(string, object)>(("errorCode", (object)val2.ErrorCode)));
				}
				else
				{
					((ControllerBase)this).PauseTick();
					DollGrabMachineComponent.PauseDollGrabMachine();
					if (isHelp)
					{
						if (IsEndlessMode)
						{
							HelpController.Instance.OpenHelpById(671);
							OnceCloseHelpInfoViewWithCondition(EUiViewName.HelpGuideView);
						}
						else
						{
							UiManager.Instance.OpenView(EUiViewName.DollGrabMachineHelpInfoView);
							OnceCloseHelpInfoViewWithCondition(EUiViewName.DollGrabMachineHelpInfoView);
						}
					}
					else
					{
						UiManager.Instance.OpenView(EUiViewName.DollGrabMachinePauseView);
					}
					EventSystem.Instance.Emit(EEventName.OnDollGrabMachinePause);
				}
			}
		}), 0);
	}

	public void ResumeDollGrabMachine()
	{
		if (!IsGameplayReadyInternal || DollGrabMachineComponent == null || IsRequesting)
		{
			return;
		}
		IsRequesting = true;
		DollGrabPauseEndRequest val = DollGrabPauseEndRequest.Create();
		val.EntityIncId = ((EntityComponent)DollGrabMachineComponent).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
		Net.Instance.Call((ERequestMessageId)26393, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			DollGrabPauseEndResponse val2 = (DollGrabPauseEndResponse)msg;
			IsRequesting = false;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					Log.Instance.Error((ELogModule)341, (ELogAuthor)94, "[PauseDollGrabMachine] Proto_DollGrabPauseEndRequest fail", new ReadOnlySpan<(string, object)>(("errorCode", (object)val2.ErrorCode)));
				}
				else
				{
					((ControllerBase)this).ResumeTick();
					DollGrabMachineComponent.ResumeDollGrabMachine();
					EventSystem.Instance.Emit(EEventName.OnDollGrabMachineResume);
					if (IsCachePreExitReason.HasValue)
					{
						PreExitDollGrabMachine(IsCachePreExitReason.Value);
						IsCachePreExitReason = null;
					}
				}
			}
		}), 0);
	}

	private void OnceCloseHelpInfoViewWithCondition(EUiViewName conditionViewName)
	{
		Action<EUiViewName, int> onCloseHelpInfoView = null;
		onCloseHelpInfoView = (EUiViewName viewName, int viewId) =>
		{
			if (!(viewName != conditionViewName))
			{
				EventSystem.Instance.Remove(EEventName.CloseView, onCloseHelpInfoView);
				OnCloseHelpInfoView(viewName, viewId);
			}
		};
		EventSystem.Instance.Add(EEventName.CloseView, onCloseHelpInfoView);
	}

	private void OnCloseHelpInfoView(EUiViewName viewName, int viewId)
	{
		if (IsGameplayReadyInternal && (viewName == EUiViewName.DollGrabMachineHelpInfoView || viewName == EUiViewName.HelpGuideView))
		{
			ResumeDollGrabMachine();
		}
	}

	private void OnAddRemainingTime(float addTime)
	{
		RemainingTimeInternal += addTime;
		AddRemainingTimeInternal += addTime;
		if (RemainingTimeInternal > RemainingTimeLimitInternal)
		{
			AddRemainingTimeInternal -= RemainingTimeInternal - RemainingTimeLimitInternal;
			RemainingTimeInternal = RemainingTimeLimitInternal;
		}
	}

	private void ToggleScreenEffect(bool toggle)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		string text = ((FSoftObjectPtr)DollGrabModel.Instance.DollGrabMachineGlobalConfig.倒计时屏幕特效).ToAssetPathName();
		if (text.Length != 0)
		{
			if (toggle && !ScreenEffectHandle.HasValue && DollGrabMachineComponent != null)
			{
				ScreenEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(DollGrabMachineComponent.ActorTransform), text, "[DollGrabMachineController.ToggleScreenEffect] 开启屏幕特效", new EffectContext(((ObjectBase)((EntityComponent)DollGrabMachineComponent).Entity).Id));
			}
			else if (!toggle && ScreenEffectHandle.HasValue)
			{
				EffectSystem.Instance.StopEffectById(ScreenEffectHandle.Value, "[DollGrabMachineController.ToggleScreenEffect] 停止屏幕特效", immediately: true);
				ScreenEffectHandle = null;
			}
		}
	}

	private void OnStartShowGrabSequence()
	{
		if (DollGrabMachineComponent != null)
		{
			if (DollGrabMachineComponent.MainDollActor == null)
			{
				DollGrabMachineComponent = null;
				return;
			}
			CameraController.Instance.MainModel.SceneCamera.DisplayComponent.SetUiActive(isActive: false);
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.SimpleLevelSequence, ELoadingPerform.CameraFade, "SimpleLevelSequenceProcess", OnStartShowGrabSequenceInternal, DollGrabModel.Instance.DollGrabMachineGlobalConfig?.黑幕淡入时间 ?? 0f, (object)(EFadeInScreenShowType)1);
		}
	}

	private void OnStartShowGrabSequenceInternal()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		if (DollGrabMachineComponent != null && DollGrabMachineComponent.MainDollActor != null)
		{
			FTransformDouble val = new FTransformDouble();
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			FVectorDouble 阿布展示播放位置 = DollGrabModel.Instance.DollGrabMachineGlobalConfig.阿布展示播放位置;
			commonTempVector.FromUeVector(ref 阿布展示播放位置);
			Vector commonTempVector2 = MathUtils.Instance.CommonTempVector;
			FTransformDouble actorTransform = DollGrabMachineComponent.ActorTransform;
			FQuat rotation = actorTransform.GetRotation();
			阿布展示播放位置 = MathUtils.Instance.CommonTempVector.ToUeVector(false);
			FVector val2 = FVectorDouble.op_Implicit(ref 阿布展示播放位置);
			FVector val3 = rotation.RotateVector(ref val2);
			commonTempVector2.FromUeVector(ref val3);
			Vector commonTempVector3 = MathUtils.Instance.CommonTempVector2;
			actorTransform = DollGrabMachineComponent.ActorTransform;
			阿布展示播放位置 = actorTransform.GetLocation();
			commonTempVector3.FromUeVector(ref 阿布展示播放位置);
			MathUtils.Instance.CommonTempVector2.Addition(MathUtils.Instance.CommonTempVector, MathUtils.Instance.CommonTempVector);
			阿布展示播放位置 = MathUtils.Instance.CommonTempVector.ToUeVector(false);
			val.SetTranslation(ref 阿布展示播放位置);
			AKuroLevelSequenceActor val4 = ActorSystem.Instance.Get<AKuroLevelSequenceActor>(AKuroLevelSequenceActor.StaticClass(), val, (AActor)null, false);
			if (val4 != null)
			{
				ShowSequenceActor = val4;
				((ALevelSequenceActor)ShowSequenceActor).SetSequence(DollGrabModel.Instance.DollGrabShowSequence);
				UObject defaultInstanceData = ((ALevelSequenceActor)ShowSequenceActor).DefaultInstanceData;
				UDefaultLevelSequenceInstanceData val5 = (UDefaultLevelSequenceInstanceData)(object)((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
				((ALevelSequenceActor)ShowSequenceActor).bOverrideInstanceData = true;
				val5.TransformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(val);
				val5.TransformOriginActor = (AActor)(object)ShowSequenceActor;
				((ALevelSequenceActor)ShowSequenceActor).DefaultInstanceData = (UObject)(object)val5;
				SetBindingInGrabSequence();
			}
		}
	}

	private void SetBindingInGrabSequence()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected Obj, but got Unknown
		if (ShowSequenceActor == null || DollGrabMachineComponent == null || DollGrabMachineComponent.MainDollActor == null)
		{
			return;
		}
		Log.Instance.Info((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineController] OnStartShowGrabSequenceInternal 绑定 播放", default(ReadOnlySpan<(string, object)>));
		TArray<AActor> val = new TArray<AActor>();
		val.Add((AActor)(object)DollGrabMachineComponent.MainDollActor);
		DollGrabMachineComponent.ToggleShowMainDollActor(toggle: true, canClear: false);
		((ALevelSequenceActor)ShowSequenceActor).SetBindingByTag(new FName("WaWa"), ref val, false, false);
		val.Empty(true);
		ShowSequenceCamera = CameraController.Instance.MainModel.SceneCamera.DisplayComponent.GetUnBoundSceneCamera(ESceneSubCameraType.Fix);
		ShowSequenceCamera.IsKeepUi = false;
		ShowSequenceCamera.FadeIn = 0f;
		ShowSequenceCamera.FadeOut = 0f;
		val.Add((AActor)(object)ShowSequenceCamera.Camera);
		((ALevelSequenceActor)ShowSequenceActor).SetBindingByTag(new FName("SequenceCamera"), ref val, false, false);
		val.Empty(true);
		ULevelSequencePlayer sequencePlayer = ((ALevelSequenceActor)ShowSequenceActor).SequencePlayer;
		if (sequencePlayer != null)
		{
			((UMovieSceneSequencePlayer)sequencePlayer).OnFinished.Add((Action)OnFinishShowGrabSequence);
		}
		BP_DollGrabMachineGlobalConfig_C dollGrabMachineGlobalConfig = DollGrabModel.Instance.DollGrabMachineGlobalConfig;
		if (dollGrabMachineGlobalConfig != null && dollGrabMachineGlobalConfig.黑幕持续时间 > 0f)
		{
			TimerSystemInstance instance = TimerSystem.Instance;
			TTimerAction val2 = _003C_003Ec._003C_003E9__68_0;
			if (val2 == null)
			{
				TTimerAction val3 = (float _) =>
				{
					LevelLoadingController.Instance.CloseLoading(ELoadingReason.SimpleLevelSequence, "SimpleLevelSequenceProcess", null, DollGrabModel.Instance.DollGrabMachineGlobalConfig?.黑幕淡出时间 ?? 0f);
				};
				_003C_003Ec._003C_003E9__68_0 = val3;
				val2 = val3;
			}
			instance.Delay(val2, dollGrabMachineGlobalConfig.黑幕持续时间 * 1000f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.SimpleLevelSequence, "SimpleLevelSequenceProcess", null, dollGrabMachineGlobalConfig?.黑幕淡出时间 ?? 0f);
		}
		if (CameraModel.Instance.MainModel.CameraMode == ECustomCameraMode.Scene)
		{
			CameraController.Instance.MainModel.SceneCamera.PlayerComponent.EnterSceneSubCamera(ShowSequenceCamera);
		}
		else
		{
			CameraController.Instance.EnterCameraMode(ECustomCameraMode.Scene, 0f, (EViewTargetBlendFunction)0);
		}
		ShowSequenceCamera.IsBinding = true;
		ULevelSequencePlayer sequencePlayer2 = ((ALevelSequenceActor)ShowSequenceActor).SequencePlayer;
		if (sequencePlayer2 != null)
		{
			((UMovieSceneSequencePlayer)sequencePlayer2).Play();
		}
	}

	private void OnFinishShowGrabSequence()
	{
		Log.Instance.Info((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineController] OnStartShowGrabSequenceInternal 播放结束", default(ReadOnlySpan<(string, object)>));
		LevelLoadingController.Instance.OpenLoading(ELoadingReason.SimpleLevelSequence, ELoadingPerform.CameraFade, "SimpleLevelSequenceProcess", () =>
		{
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Expected Obj, but got Unknown
			ULevelSequencePlayer sequencePlayer = ((ALevelSequenceActor)ShowSequenceActor).SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).OnFinished.Remove((Action)OnFinishShowGrabSequence);
			}
			ActorSystem.Instance.Put("DollGrabMachineController.ShowSequenceActorFinish", (AActor)(object)ShowSequenceActor, (TClearFunction)null);
			ShowSequenceActor = null;
			CameraController.Instance.MainModel.SceneCamera.PlayerComponent.ExitSceneSubCamera(ShowSequenceCamera);
			CameraController.Instance.MainModel.SceneCamera.DisplayComponent.RemoveBoundSceneCamera(ShowSequenceCamera);
			ShowSequenceCamera = null;
			DollGrabMachineComponent.ToggleShowMainDollActor(toggle: false, canClear: true);
			BP_DollGrabMachineGlobalConfig_C config = DollGrabModel.Instance.DollGrabMachineGlobalConfig;
			if (config != null && config.黑幕持续时间 > 0f)
			{
				TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					LevelLoadingController.Instance.CloseLoading(ELoadingReason.SimpleLevelSequence, "SimpleLevelSequenceProcess", OnCompleterShowGrabSequence, config.黑幕淡出时间);
				}), config.黑幕持续时间 * 1000f, (Stat)null, (string)null, true, 1f);
			}
			else
			{
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.SimpleLevelSequence, "SimpleLevelSequenceProcess", OnCompleterShowGrabSequence, config?.黑幕淡出时间 ?? 0f);
			}
		}, 0, (object)(EFadeInScreenShowType)1);
	}

	private void OnCompleterShowGrabSequence()
	{
		Log.Instance.Info((ELogModule)341, (ELogAuthor)94, "[DollGrabMachineController] OnStartShowGrabSequenceInternal 关闭退出黑幕", default(ReadOnlySpan<(string, object)>));
		DollGrabMachineComponent = null;
		CameraController.Instance.MainModel.SceneCamera.DisplayComponent.SetUiActive(isActive: true);
	}

	private void OnTeamLivingStateChange(bool isMyTeam, ETeamGroupType groupType, ETeamLivingState state, ETeamLivingState oldState)
	{
		if (isMyTeam && groupType == ETeamGroupType.Battle && state == ETeamLivingState.Dead)
		{
			PreExitDollGrabMachine(EDollGrabMachineEndReason.Exception);
			Log.Instance.Info((ELogModule)341, (ELogAuthor)94, "OnTeamLivingStateChange 角色死亡，关闭抓娃娃机", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void OnDollGrabEntityDestroy(ERemoveEntityType removeType, EntityHandle handle)
	{
		if ((object)handle.Entity == ((EntityComponent)DollGrabMachineComponent).Entity)
		{
			Log.Instance.Info((ELogModule)341, (ELogAuthor)94, "OnDollGrabEntityDestroy 实体销毁，关闭抓娃娃机", default(ReadOnlySpan<(string, object)>));
			Instance.PreExitDollGrabMachine(EDollGrabMachineEndReason.Exception);
			EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(handle, EEventName.RemoveEntity, OnDollGrabEntityDestroy);
		}
	}

	private void OnCloseDollGrabMachineView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.DollGrabMachineView)
		{
			PreExitDollGrabMachine(EDollGrabMachineEndReason.Exit);
		}
	}

	public static DollGrabMachineController GetOrCreateInstance()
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
		_Instance = new DollGrabMachineController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DollGrabMachineController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
