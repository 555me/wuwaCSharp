namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISheriffReasoningT
{
	public ESimpleGameplayType Type { get; set; }

	public int Id { get; set; }

	public ISheriffReasoningT()
	{
		Type = ESimpleGameplayType.Cipher;
		Id = 0;
	}
}
