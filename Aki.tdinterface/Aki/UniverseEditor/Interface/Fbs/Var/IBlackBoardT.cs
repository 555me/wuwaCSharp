namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBlackBoardT
{
	public EBlackBoardType Type { get; set; }

	public string Key { get; set; }

	public IBlackBoardT()
	{
		Type = EBlackBoardType.Boolean;
		Key = null;
	}
}
