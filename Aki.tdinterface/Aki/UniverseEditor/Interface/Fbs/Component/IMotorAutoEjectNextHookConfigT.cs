namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorAutoEjectNextHookConfigT
{
	public EMotorAutoEjectType Type { get; set; }

	public int EntityId { get; set; }

	public IMotorAutoEjectNextHookConfigT()
	{
		Type = EMotorAutoEjectType.NextHook;
		EntityId = 0;
	}
}
