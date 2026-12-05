namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFrequencyDetectT
{
	public ESimpleGameplayType Type { get; set; }

	public int Id { get; set; }

	public IFrequencyDetectT()
	{
		Type = ESimpleGameplayType.Cipher;
		Id = 0;
	}
}
