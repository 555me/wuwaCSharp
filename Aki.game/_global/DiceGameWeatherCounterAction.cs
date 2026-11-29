using System;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

internal sealed class DiceGameWeatherCounterAction : DiceGameActionBase
{
	internal DiceGameWeatherCounterAction(DiceGameMatchActionMsg action)
		: base(action)
	{
	}

	protected override UniTask ExecuteCoreAsync(CancellationToken cancellationToken)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		cancellationToken.ThrowIfCancellationRequested();
		DiceGameWeatherCountUpdateAction weatherCountUpdate = Action.WeatherCountUpdate;
		DiceGameWeatherDataComponent diceGameWeatherDataComponent = Model.GetEntity(weatherCountUpdate.UnitIncId)?.GetComponent<DiceGameWeatherDataComponent>();
		if (diceGameWeatherDataComponent == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][WeatherCount] weather data missing MatchId={Model.MatchId} Entity={weatherCountUpdate.UnitIncId}", default(ReadOnlySpan<(string, object)>));
			return UniTask.CompletedTask;
		}
		diceGameWeatherDataComponent.UpdateCurrent(weatherCountUpdate.Count);
		DiceGameWeatherViewComponent diceGameWeatherViewComponent = diceGameWeatherDataComponent.GetEntity()?.GetComponent<DiceGameWeatherViewComponent>();
		if (diceGameWeatherViewComponent == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][WeatherCount] weather view missing MatchId={Model.MatchId} Entity={diceGameWeatherDataComponent.IncId}", default(ReadOnlySpan<(string, object)>));
			return UniTask.CompletedTask;
		}
		diceGameWeatherViewComponent.RefreshCounter();
		return UniTask.CompletedTask;
	}
}
