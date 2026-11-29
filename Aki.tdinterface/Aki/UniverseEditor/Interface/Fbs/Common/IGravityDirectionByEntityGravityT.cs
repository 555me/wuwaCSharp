namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGravityDirectionByEntityGravityT
{
	public EGravityDirectionType Type { get; set; }

	public int EntityId { get; set; }

	public IGravityDirectionByEntityGravityT()
	{
		Type = EGravityDirectionType.SelfRotation;
		EntityId = 0;
	}
}
