namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBlackBoardIntT
{
	public EBlackBoardType Type { get; set; }

	public string Key { get; set; }

	public int Value { get; set; }

	public IBlackBoardIntT()
	{
		Type = EBlackBoardType.Boolean;
		Key = null;
		Value = 0;
	}
}
