namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExecBattleActionT
{
	public TExecBattleOptionUnion BattleOption { get; set; }

	public IExecBattleActionT()
	{
		BattleOption = null;
	}
}
