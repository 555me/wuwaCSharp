namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayPianoGameplayT
{
	public ESimpleGameplayType Type { get; set; }

	public int SplineEntityId { get; set; }

	public int RangeEntityId { get; set; }

	public IPlayPianoGameplayT()
	{
		Type = ESimpleGameplayType.Cipher;
		SplineEntityId = 0;
		RangeEntityId = 0;
	}
}
