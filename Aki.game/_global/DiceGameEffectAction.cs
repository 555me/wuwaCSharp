using System;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

internal sealed class DiceGameEffectAction : DiceGameActionBase
{
	internal DiceGameEffectAction(DiceGameMatchActionMsg action)
		: base(action)
	{
	}

	protected override UniTask ExecuteCoreAsync(CancellationToken cancellationToken)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		cancellationToken.ThrowIfCancellationRequested();
		Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][Effect] deprecated action received MatchId={Model.MatchId} ProducerIncId={Action.ProducerIncId}", default(ReadOnlySpan<(string, object)>));
		return UniTask.CompletedTask;
	}
}
