namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBlackBoardEntityPosT
{
	public EBlackBoardType Type { get; set; }

	public string Key { get; set; }

	public int EntityId { get; set; }

	public IBlackBoardEntityPosT()
	{
		Type = EBlackBoardType.Boolean;
		Key = null;
		EntityId = 0;
	}
}
