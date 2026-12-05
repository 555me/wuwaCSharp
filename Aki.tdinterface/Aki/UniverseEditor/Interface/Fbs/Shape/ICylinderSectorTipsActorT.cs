namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ICylinderSectorTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public float Radius { get; set; }

	public float Height { get; set; }

	public float Angle { get; set; }

	public byte NullMask { get; set; }

	public ICylinderSectorTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		Radius = 0f;
		Height = 0f;
		Angle = 0f;
		NullMask = 0;
	}
}
