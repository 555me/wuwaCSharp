namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IWuWaGoGameT
{
	public ESimpleGameplayType Type { get; set; }

	public int LevelCenterId { get; set; }

	public IWuWaGoGameT()
	{
		Type = ESimpleGameplayType.Cipher;
		LevelCenterId = 0;
	}
}
