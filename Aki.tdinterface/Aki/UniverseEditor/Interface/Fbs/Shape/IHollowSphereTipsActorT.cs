namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IHollowSphereTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public float Radius { get; set; }

	public float InnerRadius { get; set; }

	public byte NullMask { get; set; }

	public IHollowSphereTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		Radius = 0f;
		InnerRadius = 0f;
		NullMask = 0;
	}
}
