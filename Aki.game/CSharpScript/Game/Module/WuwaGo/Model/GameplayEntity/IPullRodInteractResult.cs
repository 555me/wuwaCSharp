using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public interface IPullRodInteractResult
{
	EGameplayEntityState PreviousState { get; set; }

	EGameplayEntityState CurrentState { get; set; }

	IWuWaGoInteractStateAction? StateAction { get; set; }
}
