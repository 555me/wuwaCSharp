namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBrokenRockT
{
	public ESimpleGameplayType Type { get; set; }

	public int Id { get; set; }

	public IBrokenRockT()
	{
		Type = ESimpleGameplayType.Cipher;
		Id = 0;
	}
}
