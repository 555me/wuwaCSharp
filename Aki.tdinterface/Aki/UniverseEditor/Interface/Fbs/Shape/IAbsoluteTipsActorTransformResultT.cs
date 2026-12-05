namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IAbsoluteTipsActorTransformResultT
{
	public bool IsSuccess { get; set; }

	public string Reason { get; set; }

	public ETipsActorTransformType Type { get; set; }

	public IShapeTransformT TransformWorld { get; set; }

	public IHollowTipsActorComponentT HollowTipsActorComponent { get; set; }

	public IAbsoluteTipsActorTransformResultT()
	{
		IsSuccess = false;
		Reason = null;
		Type = ETipsActorTransformType.Absolute;
		TransformWorld = null;
		HollowTipsActorComponent = null;
	}
}
