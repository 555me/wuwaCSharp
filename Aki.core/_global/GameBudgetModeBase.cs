public class GameBudgetModeBase(string ModeName, EGameBudgetMode GameBudgetMode)
{
	public string GameBudgetModeName = ModeName;

	public EGameBudgetMode Mode = GameBudgetMode;

	public virtual void OnEnterMode()
	{
	}

	public virtual void OnExitMode()
	{
	}
}
