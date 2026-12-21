using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Core.Framework;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Flow;

[TickController(0)]
public class FlowController : ControllerWithAssistantBase
{
	private enum EAssistantType
	{
		ServerNotifyCenter,
		ActionCenter,
		ActionRunner,
		LaunchCenter
	}

	public const int LOCAL_FLOWINCID = -1;

	private static FlowController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public FlowSequence FlowSequence => GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner).FlowSequence;

	public FlowShowTalk FlowShowTalk => GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner).FlowShowTalk;

	public static FlowController Instance => _Instance;

	protected override bool OnInit()
	{
		bool result = base.OnInit();
		FlowNetworks.Register();
		return result;
	}

	protected override bool OnClear()
	{
		FlowNetworks.UnRegister();
		return base.OnClear();
	}

	protected override void RegisterAssistant()
	{
		AddAssistant(0, new FlowServerNotifyCenter());
		AddAssistant(1, new FlowActionCenter());
		AddAssistant(2, new FlowActionRunner());
		AddAssistant(3, new FlowLaunchCenter());
	}

	private T? GetAssistant<T>(EAssistantType type) where T : class
	{
		if (Assistants == null)
		{
			return null;
		}
		if (Assistants.TryGetValue((int)type, out ControllerAssistantBase value))
		{
			return value as T;
		}
		return null;
	}

	public void StartNotify(FlowStartNotify notify)
	{
		GetAssistant<FlowServerNotifyCenter>(EAssistantType.ServerNotifyCenter)?.HandleFlowStartNotify(notify);
	}

	public void EndNotify(FlowEndNotify notify)
	{
		GetAssistant<FlowServerNotifyCenter>(EAssistantType.ServerNotifyCenter)?.HandleFlowEndNotify(notify);
	}

	public void SkipBlackScreenNotify(FlowServerSkipNotify notify)
	{
		GetAssistant<FlowServerNotifyCenter>(EAssistantType.ServerNotifyCenter)?.HandleFlowSkipBlackScreenNotify(notify);
	}

	public void ClearOnLeaveOnlineWorld()
	{
	}

	public FlowAction? GetFlowAction(EAction type)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return GetAssistant<FlowActionCenter>(EAssistantType.ActionCenter)?.GetFlowAction(type);
	}

	public void ExecuteActions(List<ActionInfo> actions, FlowContext context, Action callback)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.ExecuteActions(actions, context, callback);
	}

	public void FinishFlow(string reason, long? incId = null, bool isServerEnd = false)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.FinishFlow(reason, incId, isServerEnd);
	}

	public bool HasFlow(string flowListName, int flowId, int flowStateId)
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.HasFlow(flowListName, flowId, flowStateId) ?? false;
	}

	public void MarkClientError(string reason)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.MarkClientError(reason);
	}

	public FlowContext? GetCurrentContext()
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.GetCurrentContext();
	}

	public void BackgroundFlow(string reason, bool useFade = true, bool isServerEnd = false, bool stopAtNoSkipSetPlotMode = false)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.BackgroundActions(reason, useFade, isServerEnd, stopAtNoSkipSetPlotMode);
	}

	public void RunNextAction()
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.ExecuteNextAction();
	}

	public void FinishFlowByGm()
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.ForceFinishActionsByGm();
	}

	public Nullable GetCurFlowAction()
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.GetCurActionName();
	}

	public bool IsInShowTalk()
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.IsInShowTalk() ?? false;
	}

	public void ExecuteSubActions(List<ActionInfo>? actions, Action<bool> callback, bool append = false)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.ExecuteSubActions(actions, callback, append);
	}

	public UniTask WaitSubActionsFinishAsync()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.WaitSubActionsFinishAsync() ?? UniTask.CompletedTask;
	}

	public Vector? GetInteractPoint()
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.GetInteractPoint();
	}

	public IInteractCameraOffsetConfig? GetCameraOffsetConfig()
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.GetCameraOffsetConfig();
	}

	public void AddActionNext(ActionInfo actionInfo)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.AddActionNext(actionInfo);
	}

	public int GetRecommendedOption(ITalkItem? talkItem = null)
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.GetOptionToSelect(talkItem) ?? 0;
	}

	public void SelectOption(int talkId, int index)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.RecordOption(talkId, index);
	}

	public void RecordTalkItem(ITalkItem talkItem)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.RecordTalkItem(talkItem);
	}

	public PlotReviewViewData CreatePlotReviewViewData()
	{
		List<PlotReviewItemData> list = new List<PlotReviewItemData>();
		List<TalkRecord> list2 = GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.GetTalkHistory();
		if (list2 != null && list2.Count > 0)
		{
			foreach (TalkRecord item3 in list2)
			{
				if (item3.IsOption)
				{
					PlotReviewOptionItemData data = new PlotReviewOptionItemData
					{
						TalkItem = item3.TalkItem,
						OptionIndex = item3.OptionIndex.GetValueOrDefault()
					};
					PlotReviewItemData item = new PlotReviewItemData
					{
						Type = EPlotReviewItemType.Option,
						Data = data
					};
					list.Add(item);
				}
				else
				{
					PlotReviewTalkItemData data2 = new PlotReviewTalkItemData
					{
						TalkItem = item3.TalkItem,
						IsPlaying = false
					};
					PlotReviewItemData item2 = new PlotReviewItemData
					{
						Type = EPlotReviewItemType.Talk,
						Data = data2
					};
					list.Add(item2);
				}
			}
		}
		return new PlotReviewViewData
		{
			PlotReviewItemDataList = list
		};
	}

	public bool OpenPlotReviewView()
	{
		List<TalkRecord> list = GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.GetTalkHistory();
		if (list == null || list.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PlotView_001");
			return false;
		}
		PlotReviewViewData param = CreatePlotReviewViewData();
		UiManager.Instance.OpenView(EUiViewName.PlotReviewView, param);
		return true;
	}

	public void EnableSkip(bool enable)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.EnableSkip(enable);
	}

	public bool IsSkipEnabled()
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.IsSkipEnabled() ?? false;
	}

	public bool CheckCanSkipTmp()
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.CheckCanSkipTmp() ?? false;
	}

	public void CountDownSkip(bool enable)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.TriggerCountDownSkip(enable);
	}

	public void CheckDisableInput(EPlotLevel? level = null, bool seamless = false, bool disableSequenceInertiaKeeper = false)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.HandleInputBeforePlay(level, seamless, disableSequenceInertiaKeeper);
	}

	public ActionInfo? GetNextAction(bool bCheckSubAction = true)
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.GetNextAction(bCheckSubAction);
	}

	public void LogError(string text, params ReadOnlySpan<(string, object?)> pairs)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.LogError(text, pairs);
	}

	public long GetFlowIncId()
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.GetFlowIncId() ?? 0;
	}

	public void RequestPosition(IVector location, IRotator rotation)
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.RequestPosition(location, rotation);
	}

	public bool CheckViewControlBeginForC()
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.CheckViewControlBeginForC() ?? false;
	}

	public List<ActionParams> GetNameAction(EAction name)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner).GetNameAction(name);
	}

	public string GetFlowName()
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.GetFlowName() ?? string.Empty;
	}

	public bool HasPendingShowTalkOrSequenceDataAction()
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.HasPendingShowTalkOrSequenceDataAction() ?? false;
	}

	public bool CollectSeamlessFinalize(ESeamlessFinalizeFlag flag)
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.CollectSeamlessFinalize(flag) ?? false;
	}

	public void RunDeferredSeamlessFinalizeOnPlotEnd()
	{
		GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.RunDeferredSeamlessFinalizeOnPlotEnd();
	}

	public bool HasPreviousShowTalkOrSequenceDataAction()
	{
		return GetAssistant<FlowActionRunner>(EAssistantType.ActionRunner)?.HasPreviousShowTalkOrSequenceDataAction() ?? false;
	}

	public void StartFlowByRes(string res)
	{
	}

	public long StartFlow(string flowListName, int flowId, int stateId, GeneralContext? context = null, long flowIncId = 0L, bool isServerNotify = false, bool isAsync = false, bool isSkip = false, Vector? pos = null)
	{
		return GetAssistant<FlowLaunchCenter>(EAssistantType.LaunchCenter)?.StartFlow(flowListName, flowId, stateId, context, flowIncId, isServerNotify, isAsync, null, canBeAbandoned: false, isSkip, pos) ?? 0;
	}

	public long StartFlowForView(string flowListName, int flowId, int stateId, UiParam uiParam, bool canBeAbandoned = true)
	{
		return GetAssistant<FlowLaunchCenter>(EAssistantType.LaunchCenter)?.StartFlow(flowListName, flowId, stateId, null, 0L, isServerNotify: false, isAsync: false, uiParam, canBeAbandoned) ?? 0;
	}

	public long StartFlowForCallback(string flowListName, int flowId, int stateId, Action? callback, GeneralContext? context = null, long flowIncId = 0L, bool isServerNotify = false, bool isAsync = false, bool isSkip = false, Vector? pos = null)
	{
		return GetAssistant<FlowLaunchCenter>(EAssistantType.LaunchCenter).StartFlow(flowListName, flowId, stateId, context, flowIncId, isServerNotify, isAsync, null, canBeAbandoned: false, isSkip, pos, callback);
	}

	public void StartFlowForTeleportTransition(string flowListName, int flowId, int stateId, Action? callback = null)
	{
		GetAssistant<FlowLaunchCenter>(EAssistantType.LaunchCenter).StartFlow(flowListName, flowId, stateId, null, 0L, isServerNotify: false, isAsync: false, null, canBeAbandoned: false, isSkip: false, null, callback, isTeleportTransition: true);
	}

	public void StartPlotNetworkPending()
	{
		GetAssistant<FlowLaunchCenter>(EAssistantType.LaunchCenter)?.StartPlotNetworkPending();
	}

	protected override void OnTick(float delta)
	{
		GetAssistant<FlowLaunchCenter>(EAssistantType.LaunchCenter)?.Tick(delta);
	}

	public static FlowController GetOrCreateInstance()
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
		_Instance = new FlowController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FlowController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
