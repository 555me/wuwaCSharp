namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorParamsChangeConfigT
{
	public EMotorParamsChangeType Type { get; set; }

	public IMotorParamsChangeConfigT()
	{
		Type = EMotorParamsChangeType.SpeedUp;
	}
}
