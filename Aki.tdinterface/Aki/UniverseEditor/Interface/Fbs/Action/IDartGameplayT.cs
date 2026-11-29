namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDartGameplayT
{
	public ESimpleGameplayType Type { get; set; }

	public int MachineEntityId { get; set; }

	public TDartInteractTypeUnion InteractType { get; set; }

	public IDartGameplayT()
	{
		Type = ESimpleGameplayType.Cipher;
		MachineEntityId = 0;
		InteractType = null;
	}
}
