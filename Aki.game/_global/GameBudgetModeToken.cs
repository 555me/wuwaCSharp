public readonly struct GameBudgetModeToken(EGameBudgetMode mode, long id)
{
	public readonly EGameBudgetMode Mode = mode;

	public readonly long Id = id;

	public bool IsValid => Id != 0;
}
