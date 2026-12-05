namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ISplineEffectTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public int EntityId { get; set; }

	public byte NullMask { get; set; }

	public ISplineEffectTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		EntityId = 0;
		NullMask = 0;
	}
}
