namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoveToEntityT
{
	public EMoveSceneItemType Type { get; set; }

	public int EntityId { get; set; }

	public TMoveToPointTypeUnion MoveMotion { get; set; }

	public IMoveToEntityT()
	{
		Type = EMoveSceneItemType.MoveToPoint;
		EntityId = 0;
		MoveMotion = null;
	}
}
