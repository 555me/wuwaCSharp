namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDragActorT
{
	public ESimpleGameplayType Type { get; set; }

	public int TargetEntityId { get; set; }

	public IDragActorT()
	{
		Type = ESimpleGameplayType.Cipher;
		TargetEntityId = 0;
	}
}
