namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetTeleControlConfigT
{
	public ESetTeleControlType Type { get; set; }

	public int EntityId { get; set; }

	public ISetTeleControlConfigT()
	{
		Type = ESetTeleControlType.OpenGravity;
		EntityId = 0;
	}
}
