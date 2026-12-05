namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetResetPositionT
{
	public ESetTeleControlType Type { get; set; }

	public int EntityId { get; set; }

	public int PositionEntityId { get; set; }

	public ISetResetPositionT()
	{
		Type = ESetTeleControlType.OpenGravity;
		EntityId = 0;
		PositionEntityId = 0;
	}
}
