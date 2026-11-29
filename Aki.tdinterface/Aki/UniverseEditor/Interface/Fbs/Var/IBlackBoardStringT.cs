namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBlackBoardStringT
{
	public EBlackBoardType Type { get; set; }

	public string Key { get; set; }

	public string Value { get; set; }

	public IBlackBoardStringT()
	{
		Type = EBlackBoardType.Boolean;
		Key = null;
		Value = null;
	}
}
