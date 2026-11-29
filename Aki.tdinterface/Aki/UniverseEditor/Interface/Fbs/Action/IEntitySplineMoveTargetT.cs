namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEntitySplineMoveTargetT
{
	public ESplineMoveTargetType Type { get; set; }

	public int EntityId { get; set; }

	public TMoveDriveModeUnion MoveDriveMode { get; set; }

	public IEntitySplineMoveTargetT()
	{
		Type = ESplineMoveTargetType.Entity;
		EntityId = 0;
		MoveDriveMode = null;
	}
}
