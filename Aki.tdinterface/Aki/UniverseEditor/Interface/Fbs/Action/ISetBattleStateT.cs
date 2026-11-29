namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetBattleStateT
{
	public TStateOptionUnion StateOption { get; set; }

	public ISetBattleStateT()
	{
		StateOption = null;
	}
}
