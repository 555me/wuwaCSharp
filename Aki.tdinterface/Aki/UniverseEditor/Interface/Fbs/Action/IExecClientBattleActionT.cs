namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExecClientBattleActionT
{
	public TExecClientBattleOptionUnion ClientBattleOption { get; set; }

	public IExecClientBattleActionT()
	{
		ClientBattleOption = null;
	}
}
