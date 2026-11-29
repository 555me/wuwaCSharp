using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf;

internal sealed class DiceGameSelectDiceStage : DiceGameMatchStageBase
{
	private DiceGameMatchSelectDiceResponse? Response;

	internal bool IsPlayingPreview => Response != null;

	public override void Exit(DiceGameMatchStageType? next)
	{
		DiceGameMatchController instance = DiceGameMatchController.Instance;
		instance.ClearBufferedDiceSelection();
		instance.ClearDamagePreActivation();
		base.Exit(next);
	}

	protected override void CacheProtocol(IMessage? protocol)
	{
		Response = (DiceGameMatchSelectDiceResponse?)(object)((protocol is DiceGameMatchSelectDiceResponse) ? protocol : null);
	}

	protected override void ApplyProtocolState(DiceGameMatchModel model)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Invalid comparison between Unknown and I4
		DiceGameMatchController.Instance.BoardPresentation?.ClearSelectionScoreEffects();
		if (Response == null)
		{
			return;
		}
		DiceGameMatchController instance = DiceGameMatchController.Instance;
		object nextPreviewActions;
		if (Response.IsLegal)
		{
			List<int>? pendingDiceSelection = model.PendingDiceSelection;
			if (pendingDiceSelection == null || pendingDiceSelection.Count != 0)
			{
				nextPreviewActions = Response.Actions;
				goto IL_0055;
			}
		}
		nextPreviewActions = null;
		goto IL_0055;
		IL_0055:
		instance.ClearDamagePreActivation((IReadOnlyList<DiceGameMatchActionMsg>?)nextPreviewActions);
		if (Response.IsLegal)
		{
			model.CommitPendingDiceSelection();
			model.SetPreviewDamage(0);
			model.SetPreviewScore(Response.PreviewScore);
		}
		else
		{
			List<int>? pendingDiceSelection2 = model.PendingDiceSelection;
			if (pendingDiceSelection2 != null && pendingDiceSelection2.Count == 0)
			{
				model.CommitPendingDiceSelection();
				model.ClearPreviewScore();
			}
			else
			{
				model.CommitPendingDiceSelection();
				model.ClearPreviewScore();
			}
		}
		bool flag = false;
		foreach (DiceGameMatchActionMsg action in Response.Actions)
		{
			if ((int)action.ActionType == 15)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ScoreSync] selection missing full update MatchId={model.MatchId} Selected={model.SelectionState.Snapshot().Count} PreviewScore={model.PreviewScore} DisplayScore={model.DisplayScore}", default(ReadOnlySpan<(string, object)>));
		}
		model.PendingSelectionRollback = null;
		DiceGameMatchController instance2 = DiceGameMatchController.Instance;
		instance2.BattleMainView?.RefreshSelectionPreview();
		instance2.BattleMainView?.TryTriggerAllDiceSelectedGuide(model, model.SelectionState.Snapshot());
		instance2.RefreshBoardInput();
	}
}
