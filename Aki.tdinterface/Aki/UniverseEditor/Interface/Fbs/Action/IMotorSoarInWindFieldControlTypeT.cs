namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorSoarInWindFieldControlTypeT
{
	public EMotorSoarInWindFieldControlType Type { get; set; }

	public IMotorSoarInWindFieldControlTypeT()
	{
		Type = EMotorSoarInWindFieldControlType.EnterWindField;
	}
}
