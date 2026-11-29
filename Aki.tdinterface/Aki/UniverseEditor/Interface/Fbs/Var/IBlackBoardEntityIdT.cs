namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBlackBoardEntityIdT
{
	public EBlackBoardType Type { get; set; }

	public string Key { get; set; }

	public int EntityId { get; set; }

	public IBlackBoardEntityIdT()
	{
		Type = EBlackBoardType.Boolean;
		Key = null;
		EntityId = 0;
	}
}
