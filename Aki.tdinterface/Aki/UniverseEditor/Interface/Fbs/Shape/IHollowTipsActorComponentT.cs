namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IHollowTipsActorComponentT
{
	public IShapeTransformT InnerShapeCompTransform { get; set; }

	public IShapeTransformT OuterShapeCompTransform { get; set; }

	public IHollowTipsActorComponentT()
	{
		InnerShapeCompTransform = null;
		OuterShapeCompTransform = null;
	}
}
