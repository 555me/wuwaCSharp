namespace CSharpScript.Game.Module.BattleUi.Views;

public abstract class PendingProcessControllerRuleConfigBase
{
	public abstract bool IsActive();

	public abstract bool PendingProgressExCheck(TPendingProcess process);
}
