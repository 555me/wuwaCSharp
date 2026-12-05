namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableAllMotorRadioOperationT
{
	public EMotorRadioOperationType Type { get; set; }

	public IDisableAllMotorRadioOperationT()
	{
		Type = EMotorRadioOperationType.EnableAll;
	}
}
