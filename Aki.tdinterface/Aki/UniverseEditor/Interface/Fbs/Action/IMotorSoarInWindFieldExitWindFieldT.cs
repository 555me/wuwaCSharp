namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorSoarInWindFieldExitWindFieldT
{
	public EMotorSoarInWindFieldControlType Type { get; set; }

	public IMotorSoarInWindFieldExitWindFieldT()
	{
		Type = EMotorSoarInWindFieldControlType.EnterWindField;
	}
}
