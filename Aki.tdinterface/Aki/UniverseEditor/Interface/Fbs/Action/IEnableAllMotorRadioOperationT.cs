namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableAllMotorRadioOperationT
{
	public EMotorRadioOperationType Type { get; set; }

	public IEnableAllMotorRadioOperationT()
	{
		Type = EMotorRadioOperationType.EnableAll;
	}
}
