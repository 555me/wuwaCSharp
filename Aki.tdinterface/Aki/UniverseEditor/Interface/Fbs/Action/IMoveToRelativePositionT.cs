using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoveToRelativePositionT
{
	public EMoveSceneItemType Type { get; set; }

	public IVectorInfoT Point { get; set; }

	public TMoveToPointTypeUnion MoveMotion { get; set; }

	public IMoveToRelativePositionT()
	{
		Type = EMoveSceneItemType.MoveToPoint;
		Point = null;
		MoveMotion = null;
	}
}
