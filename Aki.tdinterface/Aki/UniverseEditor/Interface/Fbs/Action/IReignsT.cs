namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IReignsT
{
	public ESimpleGameplayType Type { get; set; }

	public int ReignsId { get; set; }

	public IReignsT()
	{
		Type = ESimpleGameplayType.Cipher;
		ReignsId = 0;
	}
}
