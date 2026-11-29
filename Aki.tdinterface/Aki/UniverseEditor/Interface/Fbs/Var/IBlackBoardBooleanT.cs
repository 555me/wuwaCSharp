namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBlackBoardBooleanT
{
	public EBlackBoardType Type { get; set; }

	public string Key { get; set; }

	public bool Value { get; set; }

	public IBlackBoardBooleanT()
	{
		Type = EBlackBoardType.Boolean;
		Key = null;
		Value = false;
	}
}
