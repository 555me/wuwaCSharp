namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ILaserTipsActorT
{
	public ETipsActorType Type { get; set; }

	public ETipsActorColorType ColorType { get; set; }

	public float Radius { get; set; }

	public float Height { get; set; }

	public byte NullMask { get; set; }

	public ILaserTipsActorT()
	{
		Type = ETipsActorType.Sphere;
		ColorType = ETipsActorColorType.Inner;
		Radius = 0f;
		Height = 0f;
		NullMask = 0;
	}
}
