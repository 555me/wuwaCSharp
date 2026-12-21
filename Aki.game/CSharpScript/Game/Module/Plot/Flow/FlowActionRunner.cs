using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Module.Plot.FlowActions;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Flow;

public class FlowActionRunner : ControllerAssistantBase
{
	public const int OPTION_SKIPPING_SELECTED = 0;

	public const float SKIP_FADE_TIME = 0.25f;

	public const int HANG_COUNT_DOWN = 20000;

	private const string PlotVideoKey = "PlotVideo";

	private bool HoldsPlotVideoKey;

	private FlowContext? Context;

	private readonly Dictionary<long, List<ActionRecord>> CacheFlowIncId = new Dictionary<long, List<ActionRecord>>();

	private readonly List<ActionInfo> ActionInfoList = new List<ActionInfo>();

	private readonly Queue<ActionInfo> SubActionInfoList = new Queue<ActionInfo>(4);

	private ActionInfo? CurAction;

	private FlowActionBase? CurActionInstance;

	private ActionInfo? CurSubAction;

	private FlowActionBase? CurSubActionInstance;

	private int ExecutedShowActionCount;

	public readonly FlowSequence FlowSequence = new FlowSequence();

	public readonly FlowShowTalk FlowShowTalk = new FlowShowTalk();

	private Action? ActionsCallBack;

	private readonly List<Action<bool>> SubActionsCallBack = new List<Action<bool>>();

	private CustomPromise? SubActionsIdlePromise;

	private TimerHandle? SkipTimer;

	private TimerHandle? CountDowner;

	private readonly ActionInfo DefaultSetPlotModeAction = new ActionInfo
	{
		Name = (EAction)81,
		Params = (ActionParams)new SetPlotMode
		{
			Mode = EPlotLevel.LevelC.ToEnumString(),
			IsSwitchMainRole = false,
			UseFlowCamera = true
		},
		ActionGuid = ""
	};

	public override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.PlotSequenceEnd, (Action)OnPlotSequenceEnd);
	}

	public override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.PlotSequenceEnd, (Action)OnPlotSequenceEnd);
	}

	private void OnPlotSequenceEnd()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		FlowContext context = Context;
		if (context == null || context.IsBackground || context.IsBreakdown)
		{
			return;
		}
		if (!FlowSequence.IsPlaying)
		{
			ActionInfo? curAction = CurAction;
			if (curAction == null || (int)curAction.Name != 64)
			{
				return;
			}
		}
		ActionInfo? val = ActionInfoList.FindLast((ActionInfo action) => action.Disabled != true && action.EdLocalDisabled != true);
		if (val != null && (int)val.Name == 57)
		{
			SetPlotVideoPause(pause: true);
		}
	}

	private void SetPlotVideoPause(bool pause)
	{
		if (HoldsPlotVideoKey == pause)
		{
			return;
		}
		if (pause)
		{
			if (!GameSettingsDeviceRender.Instance.IsSupportedAFME || UKismetSystemLibrary.GetConsoleVariableIntValue("r.KuroFI.Enable") != 1)
			{
				return;
			}
			GameSettingsDeviceRender.Instance.TemporaryDisableAFME("PlotVideo");
		}
		else
		{
			GameSettingsDeviceRender.Instance.CancelTemporaryDisableAFME("PlotVideo");
		}
		HoldsPlotVideoKey = pause;
	}

	protected override void OnDestroy()
	{
		SetPlotVideoPause(pause: false);
		Context = null;
		CurAction = null;
		CurActionInstance = null;
		CurSubAction = null;
		CurSubActionInstance = null;
		SubActionInfoList.Clear();
		NotifySubActionsIdle();
	}

	public void EnableSkip(bool enable)
	{
		if (Context != null)
		{
			EventSystem.Instance.Emit(EEventName.EnableSkipPlot, enable);
			Context.CanSkip = enable;
		}
	}

	public bool IsSkipEnabled()
	{
		return Context?.CanSkip ?? false;
	}

	public FlowContext? GetCurrentContext()
	{
		return Context;
	}

	public Vector? GetInteractPoint()
	{
		Entity val = null;
		if (Context?.Context != null && Context.Context.Type == EGeneralContextType.Entity)
		{
			val = EntitySystem.Instance.Get(((EntityContext)Context.Context).EntityId.Value);
		}
		if (val == null)
		{
			return null;
		}
		return val.GetComponent<PawnInteractNewComponent>()?.GetInteractController()?.GetInteractPoint();
	}

	public IInteractCameraOffsetConfig? GetCameraOffsetConfig()
	{
		Entity val = null;
		if (Context?.Context != null && Context.Context.Type == EGeneralContextType.Entity)
		{
			val = EntitySystem.Instance.Get(((EntityContext)Context.Context).EntityId.Value);
		}
		if (val == null)
		{
			return null;
		}
		return val.GetComponent<PawnInteractNewComponent>()?.GetInteractController()?.GetCameraOffsetConfig();
	}

	public bool IsInShowTalk()
	{
		if (Context != null)
		{
			return Context.CurShowTalk != null;
		}
		return false;
	}

	public Nullable GetCurActionName()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ActionInfo? curAction = CurAction;
		if (curAction == null)
		{
			ActionInfo? curSubAction = CurSubAction;
			if (curSubAction == null)
			{
				return null;
			}
			return curSubAction.Name;
		}
		return curAction.Name;
	}

	public void ExecuteActions(List<ActionInfo>? actions, FlowContext context, Action callback)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if (actions == null || actions.Count <= 0)
		{
			FinishActions();
			return;
		}
		Context = context;
		ActionInfoList.Clear();
		ActionInfoList.AddRange(actions);
		ActionInfoList.Reverse();
		List<ActionInfo> actionInfoList = ActionInfoList;
		if ((int)actionInfoList[actionInfoList.Count - 1].Name != 81)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)39, "第一个行为不是SetPlotMode，自动添加。", default(ReadOnlySpan<(string, object)>));
			ActionInfoList.Add(DefaultSetPlotModeAction);
		}
		Context.HasAdjustCamera = CheckAdjustCameraAction();
		ActionsCallBack = callback;
		bool disableFlow = PlotModel.Instance.PlotGlobalConfig.DisableFlow;
		Context.IsBackground |= disableFlow;
		NextAction();
	}

	private void NextAction()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		if (Context == null || Context.IsBreakdown || ActionInfoList.Count <= 0)
		{
			FinishActions();
			return;
		}
		List<ActionInfo> actionInfoList = ActionInfoList;
		ActionInfo val = actionInfoList[actionInfoList.Count - 1];
		ActionInfoList.RemoveAt(ActionInfoList.Count - 1);
		if (val.Disabled == true || val.EdLocalDisabled == true)
		{
			NextAction();
			return;
		}
		if (ShouldResumeAtSetPlotMode(val))
		{
			ResumeFromSegmentSkip(val);
		}
		SetPlotVideoPause((int)val.Name == 57 && !Context.IsBackground);
		ExecuteAction(val);
	}

	private void ExecuteAction(ActionInfo actionInfo)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		FlowAction flowAction = FlowController.Instance.GetFlowAction(actionInfo.Name);
		if (flowAction == null)
		{
			NextAction();
			return;
		}
		CurAction = actionInfo;
		Context.CurActionId = actionInfo.ActionId.GetValueOrDefault();
		if (IsShowAction(actionInfo.Name))
		{
			ExecutedShowActionCount++;
		}
		FlowActionBase flowActionBase = (CurActionInstance = flowAction.GetAction());
		flowActionBase.Runner = this;
		flowActionBase.Callback = OnActionFinished;
		flowActionBase.Execute(actionInfo, Context, flowAction.IsAutoFinish);
	}

	private bool ShouldResumeAtSetPlotMode(ActionInfo actionInfo)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (Context == null || !Context.IsSegmentSkipping || (int)actionInfo.Name != 81)
		{
			return false;
		}
		ActionParams val = actionInfo.Params;
		SetPlotMode val2 = (SetPlotMode)(object)((val is SetPlotMode) ? val : null);
		if (val2 == null)
		{
			return false;
		}
		return val2.NoSkip == true;
	}

	private void ResumeFromSegmentSkip(ActionInfo actionInfo)
	{
		if (Context != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Id", Context.FormatId);
			buffer[1] = ("ActionId", actionInfo.ActionId);
			instance.Info((ELogModule)115, (ELogAuthor)27, "跳过剧情: 遇到不可跳过SetPlotMode，恢复正常播放", (ReadOnlySpan<(string, object)>)buffer);
			bool isFadeSkip = Context.IsFadeSkip;
			TimerHandle? skipTimer = SkipTimer;
			if (skipTimer != null)
			{
				skipTimer.Remove();
			}
			SkipTimer = null;
			Context.IsBackground = false;
			Context.IsSegmentSkipping = false;
			Context.IsFadeSkip = false;
			PlotController.Instance.HideUi(isHidden: false, Context.FlowIncId);
			if (isFadeSkip)
			{
				PlotModel.Instance.IsFadeIn = false;
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "SkipPlot_" + Context.FormatId, null, 0.25f);
			}
		}
	}

	private void OnActionFinished(bool isSuccess, bool isContinue)
	{
		if (CurActionInstance != null)
		{
			CurActionInstance.Recycle();
		}
		CurAction = null;
		Context.CurActionId = 0;
		CurActionInstance = null;
		if (isContinue)
		{
			NextAction();
		}
	}

	public void FinishFlow(string reason, long? flowIncId = null, bool isServerEnd = false)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("reason", reason);
		buffer[1] = ("incId", flowIncId);
		instance.Info((ELogModule)115, (ELogAuthor)27, "FinishFlow", (ReadOnlySpan<(string, object)>)buffer);
		if ((!flowIncId.HasValue || !PlotModel.Instance.SetPendingPlotState(flowIncId.Value, isBreakdown: true, isBackground: true, isServerEnd)) && Context != null && (!flowIncId.HasValue || Context.FlowIncId == flowIncId))
		{
			Context.IsBreakdown = true;
			Rollback(Context.RollbackRecord);
			BackgroundActions(reason, useFade: false, isServerEnd);
		}
	}

	public void MarkClientError(string reason)
	{
		if (Context != null && !Context.HasClientError)
		{
			Context.HasClientError = true;
			LogError("剧情客户端资源异常，结束时上报ClientError", ("reason", (object)reason));
		}
	}

	public void ForceFinishActionsByGm()
	{
		if (Context != null)
		{
			if (Context.IsServerNotify)
			{
				FlowNetworks.RequestGmFinish();
			}
			Context.IsBreakdown = true;
			BackgroundActions("GM强制中断剧情", useFade: false, isServerEnd: true);
		}
	}

	private void FinishActions()
	{
		SetPlotVideoPause(pause: false);
		CurActionInstance?.Recycle();
		CurActionInstance = null;
		CurSubActionInstance?.Recycle();
		CurSubActionInstance = null;
		TimerHandle? skipTimer = SkipTimer;
		if (skipTimer != null)
		{
			skipTimer.Remove();
		}
		SkipTimer = null;
		FlowSequence.Stop(isForced: true);
		ActionInfoList.Clear();
		SubActionInfoList.Clear();
		NotifySubActionsIdle();
		CurAction = null;
		CurSubAction = null;
		ExecutedShowActionCount = 0;
		PlotController.Instance.CloseAllUi(Context?.FlowIncId);
		PlotController.Instance.EnsureFormationMemoryMaskBeforePlotEnd();
		CloseLoading(() =>
		{
			SubmitFlow();
			RunDeferredSeamlessFinalizeOnPlotEnd();
			Context = null;
			Action? actionsCallBack = ActionsCallBack;
			ActionsCallBack = null;
			actionsCallBack?.Invoke();
		});
	}

	private void CloseLoading(Action callback)
	{
		if ((Context.IsFadeSkip && !PlotModel.Instance.IsFadeIn) || !PlotModel.Instance.PlotConfig.SkipHiddenBlackScreenAtEnd)
		{
			PlotModel.Instance.IsFadeIn = false;
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "SkipPlot_" + Context?.FormatId, callback, 0.25f);
		}
		else
		{
			callback();
		}
	}

	private void SubmitFlow()
	{
		Log.Instance.Info((ELogModule)115, (ELogAuthor)39, "剧情选项", new ReadOnlySpan<(string, object)>(("选项", (object)Context.OptionsCollection)));
		KuroSdkReport.Instance.OnPlotFinish(Context);
		if (!Context.IsServerEnd && Context.IsServerNotify && !Context.IsAsync)
		{
			CacheFlowIncId[Context.FlowIncId] = new List<ActionRecord>(Context.RollbackRecord);
			FlowNetworks.RequestFlowEnd(Context.FlowIncId, Context.IsBackground || Context.HasSkipped, Context.OptionsCollection, OnEndResponse, Context.HasClientError);
		}
	}

	private void OnEndResponse(long flowIncId, Nullable errorCode)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		if (!CacheFlowIncId.Remove(flowIncId))
		{
			LogError("ContextCache undefined", default(ReadOnlySpan<(string, object)>));
		}
		else if (errorCode != (Nullable)0 && errorCode.HasValue)
		{
			if ((int)errorCode.GetValueOrDefault() == 600047)
			{
				LogError("ErrFlowNotExist", ("response flowIncId", (object)flowIncId));
				return;
			}
			Rollback(CacheFlowIncId.GetValueOrDefault(flowIncId));
			FlowNetworks.RequestFlowRestart(flowIncId);
		}
	}

	public void AddActionNext(ActionInfo actionInfo)
	{
		if (Context != null)
		{
			ActionInfoList.Add(actionInfo);
		}
	}

	public void ExecuteNextAction()
	{
		if (Context != null)
		{
			NextAction();
		}
	}

	public void ExecuteSubActions(List<ActionInfo>? actions, Action<bool>? callback = null, bool append = false)
	{
		SetupSubActions(actions, callback, append);
		if (CurSubActionInstance == null)
		{
			NextSubAction();
		}
	}

	private void SetupSubActions(List<ActionInfo>? actions, Action<bool>? callback = null, bool append = false)
	{
		if (!append)
		{
			SubActionInfoList.Clear();
			SubActionsCallBack.Clear();
		}
		if (callback != null)
		{
			SubActionsCallBack.Add(callback);
		}
		if (actions == null)
		{
			return;
		}
		foreach (ActionInfo action in actions)
		{
			SubActionInfoList.Push(action);
		}
	}

	private void NextSubAction()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (SubActionInfoList.Size <= 0)
		{
			FinishSubActions();
			return;
		}
		ActionInfo val = SubActionInfoList.Pop();
		FlowAction flowAction = FlowController.Instance.GetFlowAction(val.Name);
		if (flowAction == null)
		{
			NextSubAction();
			return;
		}
		CurSubAction = val;
		if (Context != null)
		{
			Context.CurSubActionId = val.ActionId.GetValueOrDefault();
		}
		FlowActionBase flowActionBase = (CurSubActionInstance = flowAction.GetAction());
		flowActionBase.Runner = this;
		flowActionBase.Callback = OnSubActionFinished;
		flowActionBase.Execute(val, Context, flowAction.IsAutoFinish);
	}

	private void OnSubActionFinished(bool isSuccess, bool isContinue)
	{
		if (CurSubActionInstance != null)
		{
			CurSubActionInstance.Recycle();
		}
		CurSubAction = null;
		if (Context != null)
		{
			Context.CurSubActionId = 0;
		}
		CurSubActionInstance = null;
		if (isContinue)
		{
			NextSubAction();
		}
		else
		{
			FinishSubActions(result: false);
		}
	}

	public UniTask WaitSubActionsFinishAsync()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		if (CurSubActionInstance == null)
		{
			return UniTask.CompletedTask;
		}
		if (SubActionsIdlePromise == null)
		{
			SubActionsIdlePromise = new CustomPromise();
		}
		return SubActionsIdlePromise.Promise;
	}

	private void NotifySubActionsIdle()
	{
		if (SubActionsIdlePromise != null)
		{
			CustomPromise? subActionsIdlePromise = SubActionsIdlePromise;
			SubActionsIdlePromise = null;
			subActionsIdlePromise.SetResult();
		}
	}

	private void FinishSubActions(bool result = true)
	{
		SubActionInfoList.Clear();
		NotifySubActionsIdle();
		if (SubActionsCallBack.Count == 0)
		{
			return;
		}
		List<Action<bool>> list = new List<Action<bool>>(SubActionsCallBack);
		SubActionsCallBack.Clear();
		foreach (Action<bool> item in list)
		{
			item(result);
		}
	}

	private void Rollback(List<ActionRecord> actionRecords)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (Context?.RollbackRecord == null || Context.RollbackRecord.Count == 0)
		{
			return;
		}
		foreach (ActionRecord actionRecord in actionRecords)
		{
			FlowController.Instance.GetFlowAction(actionRecord.ActionInfo.Name)?.GetAction().Rollback(actionRecord, Context);
		}
	}

	public void FinishShowCenterTextAction(Action callback)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		bool flag = true;
		if (CurAction != null)
		{
			if (ActionInfoList.Count > 0)
			{
				List<ActionInfo> actionInfoList = ActionInfoList;
				ActionInfo val = actionInfoList[actionInfoList.Count - 1];
				if (val == null)
				{
					LogError("FinishShowCenterTextAction:nextAction丢失", default(ReadOnlySpan<(string, object)>));
				}
				if ((int)val.Name == 85)
				{
					flag = false;
				}
			}
		}
		else if (CurSubAction != null && SubActionInfoList.Size > 0)
		{
			ActionInfo front = SubActionInfoList.Front;
			if (front == null)
			{
				LogError("FinishShowCenterTextAction:nextAction丢失", default(ReadOnlySpan<(string, object)>));
			}
			if ((int)front.Name == 85)
			{
				flag = false;
			}
		}
		if (flag && UiManager.Instance.IsViewOpen(EUiViewName.PlotTransitionView))
		{
			UiManager.Instance.CloseView(EUiViewName.PlotTransitionView, (bool _) =>
			{
				callback();
			});
		}
		else
		{
			callback();
		}
	}

	public void BackgroundActions(string reason, bool useFade = true, bool isServerEnd = false, bool stopAtNoSkipSetPlotMode = false)
	{
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		if (Context == null)
		{
			return;
		}
		Context.IsServerEnd = isServerEnd;
		if (Context.IsBackground)
		{
			return;
		}
		if (!Context.CanSkip && SequenceModel.Instance.IsPlaying)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "当前状态不可跳过", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("原因", reason);
		buffer[1] = ("Id", Context.FormatId);
		buffer[2] = ("ServerNotify", Context.IsServerNotify);
		buffer[3] = ("ServerEnd", Context.IsServerEnd);
		instance.Info((ELogModule)115, (ELogAuthor)27, "跳过剧情", (ReadOnlySpan<(string, object)>)buffer);
		TimerHandle? skipTimer = SkipTimer;
		if (skipTimer != null)
		{
			skipTimer.Remove();
		}
		SkipTimer = null;
		Context.IsBackground = true;
		Context.IsSegmentSkipping = stopAtNoSkipSetPlotMode;
		Context.HasSkipped = true;
		Context.IsServerEnd = isServerEnd;
		Context.IsFadeSkip = useFade;
		if (useFade)
		{
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "SkipPlot_" + Context.FormatId, null, 0.25f);
			SkipTimer = TimerSystem.Instance.Delay((TTimerAction)SkipPlot, 250f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			SkipPlot(0f);
		}
	}

	private void SkipPlot(float _)
	{
		TimerHandle? skipTimer = SkipTimer;
		if (skipTimer != null)
		{
			skipTimer.Remove();
		}
		SkipTimer = null;
		if (Context == null)
		{
			return;
		}
		PlotController.Instance.PlotViewManager.StopPlotVoiceOnInterrupt(Context.FlowIncId);
		PlotController.Instance.ClearUi(Context.FlowIncId);
		PlotController.Instance.HideUi(isHidden: true, Context.FlowIncId);
		if (Context.CurShowTalk != null)
		{
			if (FlowSequence.IsInit)
			{
				SkipSequenceTalk();
			}
			else
			{
				SkipNormalTalk();
			}
			CurSubActionInstance?.InterruptExecute();
		}
		else if (CurAction != null)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "跳过剧情: 行为", new ReadOnlySpan<(string, object)>(("ActionId", (object)CurAction.ActionId)));
			CurActionInstance?.InterruptExecute();
		}
	}

	private void SkipSequenceTalk()
	{
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "跳过剧情: 演出对话", default(ReadOnlySpan<(string, object)>));
		FlowSequence.Skip();
	}

	private void SkipNormalTalk()
	{
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "跳过剧情: 普通对话", default(ReadOnlySpan<(string, object)>));
		FlowShowTalk.Skip();
	}

	public void HandleInputBeforePlay(EPlotLevel? level, bool seamless = false, bool disableSequenceInertiaKeeper = false)
	{
		EPlotLevel valueOrDefault = level.GetValueOrDefault();
		if (!level.HasValue)
		{
			valueOrDefault = EPlotLevel.LevelC;
			level = valueOrDefault;
		}
		if (level != EPlotLevel.LevelD && level != EPlotLevel.LevelE && level != EPlotLevel.ControlEntity)
		{
			PlotModel.Instance.PlotConfig.DisableInput = true;
			EventSystem.Instance.Emit(EEventName.ForceReleaseInput, "Start Plot");
			InputDistributeController.Instance.RefreshInputTag();
			if (!disableSequenceInertiaKeeper && ((Context?.SeamlessPlot ?? false) | seamless) && level != EPlotLevel.LevelC)
			{
				PlotSequenceInertiaKeeper.Instance.Start("FlowActionRunner.HandleInputBeforePlay");
			}
		}
		else
		{
			PlotModel.Instance.PlotConfig.DisableInput = false;
		}
	}

	private bool CheckAdjustCameraAction()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		if (ActionInfoList.Count == 0)
		{
			return false;
		}
		foreach (ActionInfo actionInfo in ActionInfoList)
		{
			if ((int)actionInfo.Name == 225)
			{
				return true;
			}
		}
		return false;
	}

	public int GetOptionToSelect(ITalkItem? inTalkItem = null)
	{
		int curShowTalkActionId = Context.CurShowTalkActionId;
		ITalkItem val = inTalkItem;
		if (val == null)
		{
			foreach (ITalkItem talkItem in Context.CurShowTalk.TalkItems)
			{
				if (talkItem.Id == Context.CurTalkId)
				{
					val = talkItem;
					break;
				}
			}
		}
		if (((val != null) ? val.Options : null) == null)
		{
			return 0;
		}
		if (!Context.OptionsHistory.TryGetValue(curShowTalkActionId, out Dictionary<int, int> value) || !value.TryGetValue(val.Id, out var value2))
		{
			return 0;
		}
		int num = value2 + 1;
		if (num >= val.Options.Count)
		{
			return 0;
		}
		return num;
	}

	public int GetHistoryOptionSelect(int talkId)
	{
		if (Context?.CurShowTalk == null)
		{
			return -1;
		}
		return Context.OptionsHistory[Context.CurShowTalkActionId].GetValueOrDefault(talkId, -1);
	}

	public void RecordOption(int talkId, int optionIndex)
	{
		if (Context?.CurShowTalk == null)
		{
			return;
		}
		Context.OptionsHistory[Context.CurShowTalkActionId][talkId] = optionIndex;
		List<(int, List<(int, int)>)> optionsCollection = Context.OptionsCollection;
		optionsCollection[optionsCollection.Count - 1].Item2.Add((talkId, optionIndex));
		ITalkItem val = null;
		foreach (ITalkItem talkItem in Context.CurShowTalk.TalkItems)
		{
			if (talkItem.Id == talkId)
			{
				val = talkItem;
				break;
			}
		}
		if (val != null)
		{
			TalkRecord item = new TalkRecord
			{
				TalkItem = val,
				IsOption = true,
				OptionIndex = optionIndex
			};
			Context?.TalkHistory.Add(item);
		}
	}

	public void RecordTalkItem(ITalkItem talkItem)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable type = talkItem.Type;
		if ((type.HasValue && type != (Nullable)0) || FlowSequence.IsCurrentSubtitle(talkItem.Id))
		{
			return;
		}
		string tidTalk = talkItem.TidTalk;
		if (tidTalk != null)
		{
			string flowConfigLocalText = PublicUtil.Instance.GetFlowConfigLocalText(tidTalk);
			if (flowConfigLocalText != null && !StringUtils.IsBlank(flowConfigLocalText))
			{
				TalkRecord item = new TalkRecord
				{
					TalkItem = talkItem,
					IsOption = false
				};
				Context?.TalkHistory.Add(item);
			}
		}
	}

	public List<TalkRecord>? GetTalkHistory()
	{
		return Context?.TalkHistory;
	}

	public bool CheckCanSkipTmp()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if (ActionInfoList == null)
		{
			return false;
		}
		foreach (ActionInfo actionInfo in ActionInfoList)
		{
			if ((int)actionInfo.Name == 64)
			{
				return false;
			}
		}
		return true;
	}

	public void JumpTalk(int talkId)
	{
		if (Context.CurShowTalk != null)
		{
			if (FlowSequence.IsInit)
			{
				FlowSequence.OnJumpTalk(talkId);
			}
			else
			{
				FlowShowTalk.SwitchTalkItem(talkId);
			}
		}
	}

	public void FinishTalk()
	{
		if (Context.CurShowTalk != null)
		{
			if (FlowSequence.IsInit)
			{
				FlowSequence.OnFinishTalk();
			}
			else
			{
				FlowShowTalk.FinishShowTalk();
			}
		}
	}

	public void TriggerCountDownSkip(bool enable)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		if (enable)
		{
			TimerHandle? countDowner = CountDowner;
			if (countDowner != null)
			{
				countDowner.Remove();
			}
			CountDowner = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				BackgroundActions("D级剧情被别的界面打断", useFade: false);
				CountDowner = null;
			}), 20000f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			TimerHandle? countDowner2 = CountDowner;
			if (countDowner2 != null)
			{
				countDowner2.Remove();
			}
			CountDowner = null;
		}
	}

	public bool HasFlow(string flowListName, int flowId, int flowStateId)
	{
		if (Context != null && Context.FlowListName == flowListName && Context.FlowId == flowId && Context.FlowStateId == flowStateId)
		{
			return true;
		}
		foreach (PlotInfo plotPending in PlotModel.Instance.PlotPendingList)
		{
			if (plotPending.FlowListName == flowListName && plotPending.FlowId == flowId && plotPending.StateId == flowStateId)
			{
				return true;
			}
		}
		return false;
	}

	public ActionInfo? GetNextAction(bool checkSubAction)
	{
		if (Context == null)
		{
			return null;
		}
		if (checkSubAction && SubActionInfoList.Size > 0)
		{
			return SubActionInfoList.Front;
		}
		if (ActionInfoList.Count <= 0)
		{
			return null;
		}
		List<ActionInfo> actionInfoList = ActionInfoList;
		return actionInfoList[actionInfoList.Count - 1];
	}

	public void LogError(string text, params ReadOnlySpan<(string, object?)> pairs)
	{
		if (Context != null)
		{
			Context?.LogError(text, pairs);
		}
		else
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)27, text, pairs);
		}
	}

	public long GetFlowIncId()
	{
		return Context.FlowIncId;
	}

	public void RequestPosition(IVector location, IRotator rotation)
	{
		FlowNetworks.RequestSeqEndPosition(Context, location, rotation);
	}

	public bool CheckViewControlBeginForC()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		for (int num = ActionInfoList.Count - 1; num > 0; num--)
		{
			ActionInfo val = ActionInfoList[num];
			if ((int)val.Name == 87)
			{
				return true;
			}
			if ((int)val.Name == 179)
			{
				return ((BeginFlowTemplate)val.Params).UseFreeCamera == true;
			}
		}
		return true;
	}

	public List<ActionParams> GetNameAction(EAction actionName)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		List<ActionParams> list = new List<ActionParams>();
		foreach (ActionInfo actionInfo in ActionInfoList)
		{
			if (actionInfo.Name == actionName)
			{
				list.Add(actionInfo.Params);
			}
		}
		if (Context?.CurShowTalk != null)
		{
			list.Add((ActionParams)(object)Context.CurShowTalk);
		}
		return list;
	}

	public string GetFlowName()
	{
		return Context?.FormatId ?? "";
	}

	public bool HasPendingShowTalkOrSequenceDataAction()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		for (int num = ActionInfoList.Count - 1; num >= 0; num--)
		{
			if (IsShowAction(ActionInfoList[num].Name))
			{
				return true;
			}
		}
		return false;
	}

	public bool CollectSeamlessFinalize(ESeamlessFinalizeFlag flag)
	{
		if (Context == null || !Context.SeamlessPlot)
		{
			return false;
		}
		if (Context.IsBackground)
		{
			return false;
		}
		if (!HasPendingShowTalkOrSequenceDataAction())
		{
			return false;
		}
		Context.AddDeferredFinalizeFlag(flag);
		return true;
	}

	public bool HasPreviousShowTalkOrSequenceDataAction()
	{
		return ExecutedShowActionCount > 1;
	}

	private static bool IsShowAction(EAction name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)name != 87 && (int)name != 64)
		{
			return (int)name == 57;
		}
		return true;
	}

	public void RunDeferredSeamlessFinalizeOnPlotEnd()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (Context == null)
		{
			return;
		}
		ESeamlessFinalizeFlag eSeamlessFinalizeFlag = Context.ConsumeDeferredFinalizeFlags();
		if (eSeamlessFinalizeFlag != ESeamlessFinalizeFlag.None)
		{
			if (eSeamlessFinalizeFlag.HasFlag(ESeamlessFinalizeFlag.ExitSequenceCamera))
			{
				CameraController.Instance.ExitCameraMode(ECustomCameraMode.Sequence, 0f, (EViewTargetBlendFunction)0);
			}
			if (eSeamlessFinalizeFlag.HasFlag(ESeamlessFinalizeFlag.ExitMovieMode))
			{
				MovieModeController.Instance.ExitMovieMode(new ExitMovieModeParams
				{
					BlendTime = 0f
				});
				SequenceModel.Instance.EnablingUiBlend = false;
			}
			if (eSeamlessFinalizeFlag.HasFlag(ESeamlessFinalizeFlag.UiRemoveAspectView))
			{
				PlotController.Instance.RemoveAspectTransformView();
			}
			if (eSeamlessFinalizeFlag.HasFlag(ESeamlessFinalizeFlag.TemplateResetCamera))
			{
				PlotModel.Instance.SwitchCameraMode(EPlotCameraMode.Main);
				CameraController.Instance.MainModel.FightCamera.LogicComponent.ResetArmLengthAndRotation(PlotModel.Instance.PlotGlobalConfig.PlotTemplateCameraExitRotation.ToUeRotator());
			}
		}
	}

	public FlowActionRunner()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
	}
}
