namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMorseCodeT
{
	public ESimpleGameplayType Type { get; set; }

	public string MorseCodeId { get; set; }

	public IMorseCodeT()
	{
		Type = ESimpleGameplayType.Cipher;
		MorseCodeId = null;
	}
}
