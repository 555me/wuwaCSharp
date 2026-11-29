namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoveSceneItemTypeT
{
	public EMoveSceneItemType Type { get; set; }

	public IMoveSceneItemTypeT()
	{
		Type = EMoveSceneItemType.MoveToPoint;
	}
}
