namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorAutoEjectPositionEntityConfigT
{
	public EMotorAutoEjectType Type { get; set; }

	public int EntityId { get; set; }

	public IMotorAutoEjectPositionEntityConfigT()
	{
		Type = EMotorAutoEjectType.NextHook;
		EntityId = 0;
	}
}
