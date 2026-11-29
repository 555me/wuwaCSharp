namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDollGrabShowcaseT
{
	public ESimpleGameplayType Type { get; set; }

	public int ShowcaseEntityId { get; set; }

	public IDollGrabShowcaseT()
	{
		Type = ESimpleGameplayType.Cipher;
		ShowcaseEntityId = 0;
	}
}
