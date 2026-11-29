using System;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

internal sealed class DiceGameEntityPreActivateAction : DiceGameActionBase
{
	internal DiceGameEntityPreActivateAction(DiceGameMatchActionMsg action)
		: base(action)
	{
	}

	protected override UniTask ExecuteCoreAsync(CancellationToken cancellationToken)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		cancellationToken.ThrowIfCancellationRequested();
		DiceGameUnitPreActivateAction preActivate = Action.PreActivate;
		DiceGameEntityViewComponent diceGameEntityViewComponent = Model.GetEntity(preActivate.UnitIncId)?.GetComponent<DiceGameEntityViewComponent>();
		if (diceGameEntityViewComponent == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][PreActivate] entity view missing MatchId={Model.MatchId} Entity={preActivate.UnitIncId}", default(ReadOnlySpan<(string, object)>));
			return UniTask.CompletedTask;
		}
		diceGameEntityViewComponent.SetPreActivation(preActivate.IsActivate);
		return UniTask.CompletedTask;
	}
}
