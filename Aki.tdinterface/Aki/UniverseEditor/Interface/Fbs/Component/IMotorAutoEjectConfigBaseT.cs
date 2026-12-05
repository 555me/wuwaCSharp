namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorAutoEjectConfigBaseT
{
	public EMotorAutoEjectType Type { get; set; }

	public IMotorAutoEjectConfigBaseT()
	{
		Type = EMotorAutoEjectType.NextHook;
	}
}
