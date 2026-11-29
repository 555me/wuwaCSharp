using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public class PullRodInteractResult : IPullRodInteractResult
{
	public required EGameplayEntityState PreviousState { get; set; }

	public required EGameplayEntityState CurrentState { get; set; }

	public IWuWaGoInteractStateAction? StateAction { get; set; }
}
