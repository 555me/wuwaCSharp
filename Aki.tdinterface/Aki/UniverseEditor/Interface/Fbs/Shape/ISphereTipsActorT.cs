namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ISphereTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public float Radius { get; set; }

	public byte NullMask { get; set; }

	public ISphereTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		Radius = 0f;
		NullMask = 0;
	}
}
