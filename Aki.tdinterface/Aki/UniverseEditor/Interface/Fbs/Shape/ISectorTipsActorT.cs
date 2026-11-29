namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ISectorTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public float Radius { get; set; }

	public float Angle { get; set; }

	public float Offset { get; set; }

	public byte NullMask { get; set; }

	public ISectorTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		Radius = 0f;
		Angle = 0f;
		Offset = 0f;
		NullMask = 0;
	}
}
