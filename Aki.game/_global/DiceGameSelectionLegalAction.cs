using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

internal sealed class DiceGameSelectionLegalAction : DiceGameActionBase
{
	internal DiceGameSelectionLegalAction(DiceGameMatchActionMsg action)
		: base(action)
	{
	}

	protected override UniTask ExecuteCoreAsync(CancellationToken cancellationToken)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		cancellationToken.ThrowIfCancellationRequested();
		DiceGameRefreshIllegalDiceAction refreshIllegalDice = Action.RefreshIllegalDice;
		if (!refreshIllegalDice.Illegal)
		{
			Model.ClearPreviewScore();
		}
		Board?.SyncDiceInteraction(Model.SelectionState.Snapshot(), refreshIllegalDice.Illegal);
		GetBattleView()?.RefreshSelectionPreview();
		return UniTask.CompletedTask;
	}
}
