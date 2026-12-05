namespace CSharpScript.Game.Module.PhantomArena;

public class CardFilterContext
{
	public required ECardCostFilter CostFilter;

	public required ECardTabType ElementFilter;

	public required bool IncludeLocked;
}
