namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBlackBoardVectorT
{
	public EBlackBoardType Type { get; set; }

	public string Key { get; set; }

	public IVectorInfoT Vector { get; set; }

	public IBlackBoardVectorT()
	{
		Type = EBlackBoardType.Boolean;
		Key = null;
		Vector = null;
	}
}
