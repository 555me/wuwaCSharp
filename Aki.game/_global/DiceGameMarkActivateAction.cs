using System;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

internal sealed class DiceGameMarkActivateAction : DiceGameActionBase
{
	internal DiceGameMarkActivateAction(DiceGameMatchActionMsg action)
		: base(action)
	{
	}

	protected override UniTask ExecuteCoreAsync(CancellationToken cancellationToken)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		cancellationToken.ThrowIfCancellationRequested();
		DiceGameMatchMarkActivateAction markActivate = Action.MarkActivate;
		DiceGameBadgeDataComponent diceGameBadgeDataComponent = Model.GetEntity(markActivate.UnitIncId)?.GetComponent<DiceGameBadgeDataComponent>();
		if (diceGameBadgeDataComponent == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][MarkActivate] badge data missing MatchId={Model.MatchId} Entity={markActivate.UnitIncId}", default(ReadOnlySpan<(string, object)>));
			return UniTask.CompletedTask;
		}
		diceGameBadgeDataComponent.SetMarkActive(markActivate.Type, active: true);
		DiceGameEntityViewComponent diceGameEntityViewComponent = diceGameBadgeDataComponent.GetEntity()?.GetComponent<DiceGameEntityViewComponent>();
		if (diceGameEntityViewComponent == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][MarkActivate] badge view missing MatchId={Model.MatchId} Entity={diceGameBadgeDataComponent.IncId}", default(ReadOnlySpan<(string, object)>));
			return UniTask.CompletedTask;
		}
		diceGameEntityViewComponent.RefreshData();
		if ((int)markActivate.Type == 0)
		{
			if (!(diceGameEntityViewComponent is DiceGameCoreBadgeViewComponent diceGameCoreBadgeViewComponent))
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][MarkActivate] anger core view missing MatchId={Model.MatchId} Entity={diceGameBadgeDataComponent.IncId}", default(ReadOnlySpan<(string, object)>));
				return UniTask.CompletedTask;
			}
			return diceGameCoreBadgeViewComponent.PlayExplicitAnimAsync("Angry", cancellationToken);
		}
		return UniTask.CompletedTask;
	}
}
