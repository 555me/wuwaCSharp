namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDollGrabT
{
	public ESimpleGameplayType Type { get; set; }

	public int TargetDollGrabMachineId { get; set; }

	public IDollGrabT()
	{
		Type = ESimpleGameplayType.Cipher;
		TargetDollGrabMachineId = 0;
	}
}
