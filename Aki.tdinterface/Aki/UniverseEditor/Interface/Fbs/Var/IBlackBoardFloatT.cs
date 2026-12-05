namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBlackBoardFloatT
{
	public EBlackBoardType Type { get; set; }

	public string Key { get; set; }

	public float Value { get; set; }

	public IBlackBoardFloatT()
	{
		Type = EBlackBoardType.Boolean;
		Key = null;
		Value = 0f;
	}
}
