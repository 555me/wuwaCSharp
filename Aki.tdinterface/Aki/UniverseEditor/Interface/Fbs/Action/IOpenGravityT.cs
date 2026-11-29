namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenGravityT
{
	public ESetTeleControlType Type { get; set; }

	public int EntityId { get; set; }

	public int PositionEntityId { get; set; }

	public byte NullMask { get; set; }

	public IOpenGravityT()
	{
		Type = ESetTeleControlType.OpenGravity;
		EntityId = 0;
		PositionEntityId = 0;
		NullMask = 0;
	}
}
