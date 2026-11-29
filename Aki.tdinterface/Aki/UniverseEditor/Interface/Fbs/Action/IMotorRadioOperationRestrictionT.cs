namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorRadioOperationRestrictionT
{
	public EMotorRadioOperationType Type { get; set; }

	public IMotorRadioOperationRestrictionT()
	{
		Type = EMotorRadioOperationType.EnableAll;
	}
}
