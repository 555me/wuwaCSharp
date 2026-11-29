using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public sealed class DartsBubbleController
{
	private const float DISPLAY_DURATION_SECONDS = 3f;

	private const float MILLISECONDS_PER_SECOND = 1000f;

	private readonly DartsRuntimeConfig Config;

	private readonly Func<DartsMatchState> GetMatchState;

	private readonly DartsBubblePortraitRepository Portraits;

	private readonly TTimerAction HideDialogueCallback;

	private TimerHandle? HideTimer;

	private EDartsSide ActiveSide;

	private bool SuppressTurnScoreBubble;

	public DartsBubbleController(DartsRuntimeConfig config, Func<DartsMatchState> getMatchState, DartsBubblePortraitRepository portraits)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		Config = config;
		GetMatchState = getMatchState;
		Portraits = portraits;
		HideDialogueCallback = HideDialogue;
	}

	public void BeginTurn(EDartsSide side)
	{
		ActiveSide = side;
		SuppressTurnScoreBubble = false;
	}

	public void TryShowPlayerSkillBubble(IBubbleIndex? flow, int throwIndex)
	{
		if (flow != null)
		{
			TryShow(EDartsSide.Player, flow);
		}
	}

	public void TryShowOpponentSkillBubble(DartsSkillBubblePlan? bubble, int throwIndex)
	{
		if (bubble != null)
		{
			if (DartsBubblePolicy.ShouldSuppressTurnScoreBubble(bubble.AbilityType, throwIndex))
			{
				SuppressTurnScoreBubble = true;
			}
			TryShow(EDartsSide.Opponent, bubble.Flow);
		}
	}

	public void OnThrowCommitted(DartsThrowRecord record)
	{
	}

	public void TryShowTurnScoreBubble(DartsTurnSummary summary)
	{
	}

	public void Cancel()
	{
		TimerHandle? hideTimer = HideTimer;
		if (hideTimer != null)
		{
			hideTimer.Remove();
		}
		HideTimer = null;
		GetMainView()?.HideDialogueImmediately();
		SuppressTurnScoreBubble = false;
	}

	private void TryShow(EDartsSide speaker, IBubbleIndex? flow)
	{
		if (flow == null)
		{
			return;
		}
		string text = ResolveText(flow);
		DartsMainView mainView = GetMainView();
		if (!string.IsNullOrEmpty(text) && mainView != null)
		{
			TimerHandle? hideTimer = HideTimer;
			if (hideTimer != null)
			{
				hideTimer.Remove();
			}
			HideTimer = TimerSystem.Instance.Delay(HideDialogueCallback, 3000f, (Stat)null, (string)null, true, 1f);
			mainView.ShowDialogue(new DartsBubbleDisplayData(text, Portraits.Get(speaker)));
		}
	}

	private string ResolveText(IBubbleIndex flow)
	{
		if (string.IsNullOrEmpty(((IFlowIndex)flow).FlowListName) || ((IFlowIndex)flow).FlowId <= 0)
		{
			return "";
		}
		int valueOrDefault = flow.StateId.GetValueOrDefault();
		ShowTalk? randomFlow = FlowConfig.Instance.GetRandomFlow(((IFlowIndex)flow).FlowListName, ((IFlowIndex)flow).FlowId, null, valueOrDefault);
		List<ITalkItem> list = ((randomFlow != null) ? randomFlow.TalkItems : null);
		if (list == null || list.Count == 0)
		{
			LogInvalidFlow(flow, valueOrDefault);
			return "";
		}
		for (int i = 0; i < list.Count; i++)
		{
			string tidTalk = list[i].TidTalk;
			if (!string.IsNullOrEmpty(tidTalk))
			{
				string text = PublicUtil.Instance.GetFlowConfigLocalText(tidTalk) ?? tidTalk;
				return PlotModel.Instance?.PlotTextReplacer.Replace(text) ?? text;
			}
		}
		LogInvalidFlow(flow, valueOrDefault);
		return "";
	}

	private static DartsMainView? GetMainView()
	{
		return UiManager.Instance.GetViewByName(EUiViewName.DartsMainView) as DartsMainView;
	}

	private void HideDialogue(float _)
	{
		HideTimer = null;
		GetMainView()?.HideDialogue();
	}

	private static void LogInvalidFlow(IBubbleIndex flow, int stateId)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("flowListName", ((IFlowIndex)flow).FlowListName);
		buffer[1] = ("flowId", ((IFlowIndex)flow).FlowId);
		buffer[2] = ("stateId", stateId);
		instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsBubbleController] Bubble flow has no valid talk item", (ReadOnlySpan<(string, object)>)buffer);
	}
}
