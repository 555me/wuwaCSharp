using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoveToPointT
{
	public EMoveSceneItemType Type { get; set; }

	public IVectorInfoT Point { get; set; }

	public float Time { get; set; }

	public TMoveToPointTypeUnion MoveMotion { get; set; }

	public IMoveToPointT()
	{
		Type = EMoveSceneItemType.MoveToPoint;
		Point = null;
		Time = 0f;
		MoveMotion = null;
	}
}
