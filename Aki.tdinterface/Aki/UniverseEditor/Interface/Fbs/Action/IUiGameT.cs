namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUiGameT
{
	public ESimpleGameplayType Type { get; set; }

	public IUiGameT()
	{
		Type = ESimpleGameplayType.Cipher;
	}
}
